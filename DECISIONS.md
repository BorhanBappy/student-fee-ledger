# Decisions

## Architecture

**A modular monolith in one API project.** The scope is small, but a payment, its receipt number and
the balance must be written in one transaction. Microservices would make that complicated.
Each module has its own folder.
*Trade-off:* the compiler does not enforce the module boundaries.

**A generic entity and repository.** Every table row has a GUID id, `CreatedAt` and `UpdatedAt`, and
`IRepository<T>` offers create, read, update and delete. A feature uses only what it needs: financial
records are never updated or deleted.
*Trade-off:* an extra layer on top of `DbContext`.

**Version 7 GUIDs as ids.** They cannot be guessed like sequence numbers and still sort roughly by time.
Where an exact order matters (courses of a program), it is stored explicitly.

**No soft delete.** The requirements have no delete operation.

**No login.** The requirements say it is not needed. The cashier picks a branch from a dropdown.

## Branches

- **A three-digit branch code** (`001` to `999`) is used in receipt numbers. It can be given when the
  branch is created; otherwise the system assigns the next free one. It cannot be changed later.
  Letters from the branch name would break the "10 digit" rule, and two names can start the same way.
- **Branch names are unique**, ignoring case and surrounding spaces. Two identical entries in the
  dropdown could make a cashier pick the wrong branch. A unique index in the database enforces this.

## Programs and courses

- **Program names are not unique.** Different batches may share a name.
- **Course names are unique within a program.**
- **A program can be created without courses.** `POST /programs` still accepts courses, but they are optional.
  `POST /programs/{programId}/courses` adds one later. The Setup screens follow this: first the program, then
  its courses and fees. A program with no course cannot be chosen for an admission.
- **A fee is a whole number of taka from 0 to 1,000,000,000.** The upper limit keeps sums from overflowing.

## Admission and discount

- **The discount is rounded once, on the total fee,** half up. Each course first gets its share rounded
  down; the remaining taka go one each to the courses with the largest fraction, earlier course first
  on a tie. The course discounts therefore always add up to the total.
- **Fees are copied to the student at admission.** Later fee changes do not touch existing students.
- **The admission branch is the branch selected in the dropdown.**
- **Every admission is a separate student record,** even with the same mobile number.
- **A mobile number is 6 to 15 digits with an optional leading `+`;** spaces and hyphens are removed.
  The requirements give no format.
- **A missing discount means 0%.**
- **A module may read another module's tables, but writes only its own.**

## Payments and reversals

- **The due is never stored.** It is the payable minus the payments that are not reversed.
- **The student row is locked** (`SELECT ... FOR UPDATE`) for a payment or a reversal. A lock in
  memory would not work with several instances.
- **Receipt numbers come from a counter on the branch row,** increased in the payment transaction. A
  failed payment rolls the counter back, so there is no gap. A database sequence would leave gaps.
  *Trade-off:* payments of one branch are saved one after another.
- **`Idempotency-Key` is optional.** A repeated key returns the first payment with `201`; the same key
  with different data returns `409`.
- **`receivedAt` needs a time offset** and cannot be in the future. Without it, the current time is used.
- **A payment may be received at any branch,** and takes that branch's receipt number.
- **A `receivedAt` in the past is allowed,** even before the admission, because a cashier may enter a
  payment late. Such a payment changes the report of that earlier day.

## Reports

- **A day is a day in Dhaka,** from 00:00 to 24:00 at UTC+6, whatever time zone the server runs in.
  Bangladesh has used UTC+6 all year since 2009, so a fixed offset is used instead of a time zone database.
- **The collection report lists every payment received that day,** also one reversed later. Its reversal
  is listed on the day it was made, at the branch that received the payment. So a later reversal never
  changes an earlier day. `net = collected − reversed`, and can be negative.
- **A date is required** in the form `YYYY-MM-DD`. A future date is allowed and simply shows nothing.
- **Month, year and range totals use a second endpoint,** `GET /collections?from=&to=&branchId=`, so the
  assignment's `GET /branches/{branchId}/collections?date=` stays as specified. Without `branchId` it adds
  up all branches. The rules are the same as for one day. The list is by day up to 31 days, by month beyond
  that. A range is limited to 3 years, and the sums are made in memory over three columns per row, which is
  fine for that limit but would move into SQL (`GROUP BY`) for production.
- **The due report (bonus) groups students by the branch of admission,** wherever they paid, because the
  admission branch is responsible for collecting the due. API: `GET /branches/{branchId}/dues`.
- **Reports read the tables of other modules** and write nothing.

## Redis

**Only the program list is cached.** It is read often and changes rarely. Dues and payments are not
cached, because showing an outdated balance is not acceptable.

- The cache key carries a version number, which increases on every change.
- Entries expire after 60 seconds.
- If Redis is down, the application reads from the database.

*Trade-off:* if Redis is unreachable at the moment a fee changes, the old list can be shown for up to 60 seconds.

## Frontend

- **The cashier's branch is chosen at the top of the page** and remembered in the browser. Without a
  branch, admission and payment are disabled.
- **A payment carries an `Idempotency-Key`.** The key changes after a success, and after a `4xx`
  answer, because then nothing was saved. After a network error, a timeout or a `5xx` the payment may
  have been saved, so a retry sends the same key and gets the saved payment back instead of a second one.
- **A second click is ignored while a request runs.** A disabled button alone is not enough: two fast
  clicks can both fire before the button is drawn as disabled.
- **Times are shown and entered in Dhaka time,** whatever the time zone of the browser. Dhaka has no
  daylight saving time, so an entered time is sent with `+06:00`.
- **Failed requests show the message from the server.** If the server cannot be reached, the page says
  so; a screen that crashes shows an error with a reload button instead of a blank page.

## What I would change for production

- Login, `Admin` and `Cashier` roles, and a record of who did what
- Run migrations as a separate deployment step, not at application start
- Keep passwords in a secret manager, not in configuration files
- Add pagination to lists
