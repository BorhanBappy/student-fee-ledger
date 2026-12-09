# Student Fee and Due Ledger

A system for branches, programs, admissions, payments and daily collection reports.

- **Backend:** .NET 10 Minimal API, EF Core, PostgreSQL, Redis
- **Frontend:** React, TypeScript, Vite, Mantine, TanStack Query, Axios

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js 22.12](https://nodejs.org/) or later
- Docker (to run PostgreSQL and Redis)

## Run the application

```bash
docker compose up -d
dotnet run --project backend/src/FeeLedger.Api
```

The backend listens on `http://localhost:8080`. The tables are created on the first start.
Interactive API page: `http://localhost:8080/scalar`
OpenAPI document: `http://localhost:8080/openapi/v1.json`

Start the frontend in a second terminal:

```bash
cd frontend
npm install
npm run dev
```

Open `http://localhost:5173`. Create a branch and a program on the **Setup** screen first, then
select the branch at the top of the page.

## Run the tests

Docker must be running. The tests create their own temporary PostgreSQL and Redis containers.

```bash
dotnet test backend/FeeLedger.slnx
```

The frontend tests need no backend. They run in the `America/New_York` time zone, to prove that
times are shown in Dhaka time whatever the zone of the browser.

```bash
cd frontend
npm test
```

## Environment variables

| Variable | Purpose | Default |
|---|---|---|
| `ConnectionStrings__Postgres` | PostgreSQL connection | `Host=localhost;Port=5432;Database=fee_ledger;Username=fee_ledger;Password=fee_ledger` |
| `ConnectionStrings__Redis` | Redis connection | `localhost:6379` |
| `Cors__Origin` | Address of the frontend | `http://localhost:5173` |
| `VITE_API_URL` | Address of the backend, for the frontend (`frontend/.env`, see `.env.example`) | `http://localhost:8080` |

## API

| Method and path | Purpose |
|---|---|
| `POST /branches` | Create a branch; `code` is optional |
| `GET /branches` | List branches |
| `POST /programs` | Create a program with its courses |
| `GET /programs` | List programs with the current course fees |
| `PATCH /courses/{courseId}` | Change a course fee |
| `POST /students` | Admit a student; returns fee, discount and payable per course |
| `GET /students?search=` | List students with their dues; search by name or mobile |
| `GET /students/{studentId}` | The full account of one student |
| `POST /students/{studentId}/payments` | Receive a payment; optional `Idempotency-Key` header |
| `POST /payments/{paymentId}/reversal` | Reverse a payment, with a reason |
| `GET /branches/{branchId}/collections?date=YYYY-MM-DD` | Collection of one branch on one Dhaka day |
| `GET /branches/{branchId}/dues` | Due of the students admitted at a branch, by program (bonus) |

## Load test

[k6](https://grafana.com/docs/k6/latest/set-up/install-k6/) script: `load-test/payments.js`. It creates a
branch, a program and 50 students, then sends 600 payment attempts a minute. Each student owes 1,000 taka
and each payment is 100 taka, so many attempts are refused with `422` on purpose. At the end it reads
every student back and checks that:

- no student paid more than the payable
- the receipt numbers run from 1 without a gap or a duplicate
- every receipt number is 10 digits and starts with the branch code

Run it while the application is running:

```bash
k6 run load-test/payments.js
```

Or without installing k6:

```bash
docker run --rm -i -e BASE_URLS=http://host.docker.internal:8080 grafana/k6 run - < load-test/payments.js
```

To spread the requests over two instances of the API, start a second one on another port and pass both:

```bash
dotnet run --project backend/src/FeeLedger.Api --no-build -- --urls http://localhost:8081
k6 run -e BASE_URLS=http://localhost:8080,http://localhost:8081 load-test/payments.js
```

`RATE` (attempts per minute), `DURATION` and `STUDENTS` can be changed the same way with `-e`.

### Results

_To be filled in after the run._
