# AI usage

## Which tool, for which part

I used **Claude Code (Anthropic Claude)** for:

- Analysing the requirements and discussing the architecture and database design
- Writing backend code and tests
- Writing frontend code and tests
- Project setup and learning notes

I discussed and approved the decisions, for example .NET 10 Minimal API and a modular monolith.
I ran Docker and the tests myself.

## Where the AI was wrong, and how it was caught

| Mistake | How it was caught | Fix |
|---|---|---|
| Proposed a separate `ledger_entries` table, which would have stored the same money in two places | I asked it to read the requirements again | Table dropped; the due is calculated from payments and reversals |
| Proposed rejecting a `receivedAt` earlier than the admission, although the requirements only forbid future times | Comparing with the requirements while writing the full plan | Restriction dropped |
| Adding packages pulled `11.x` versions instead of .NET 10, and some packages were not added at all | Checking the `.csproj` files | Versions pinned to `10.x` |
| Unreadable JSON returned only "Bad Request" outside Development, which a user cannot understand | Running the app and sending requests by hand | `ThrowOnBadRequest` enabled, with a test |
| Request classes with the same nested name collapsed into one OpenAPI schema, so `POST /branches` showed the body of the fee change | I saw `"fee"` in the API page for creating a branch | Schema names prefixed with the feature name, with a test |
