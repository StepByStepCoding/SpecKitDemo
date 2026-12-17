# Quickstart: validate loan renewal

Prerequisite: .NET 10 SDK. Run from the repo root.

## Automated

```sh
dotnet build
dotnet test
```

Expected: the 8 existing tests pass unmodified, plus the new tests in `tests/BookNest.Tests/LoanRenewalTests.cs`, which should cover:

| Scenario | Expected | Requirement |
|---|---|---|
| Renew before the due date | Due date = old due date + 14 days; same loan identity | FR-002, FR-003, FR-009 |
| Renew at exactly the due date | Succeeds | FR-006 boundary |
| Renew with 3 active loans | Succeeds; still 3 active loans, renewed loan listed once | FR-003 |
| Renew unknown id | `Loan not found.` | FR-004 |
| Renew a returned loan | `Loan is already returned.`; loan unchanged | FR-005, FR-008 |
| Renew an overdue loan | `Loan is overdue.`; loan unchanged | FR-006, FR-008 |
| Renew a second time | `Loan has already been renewed.`; loan unchanged | FR-007, FR-008 |
| Check overdue at new due date, then just after | Not overdue, then overdue | FR-010 |

## Manual (HTTP)

```sh
dotnet run --project src/BookNest --urls http://localhost:5080
```

1. `POST /loans` with `{ "bookId": 1, "memberId": "m1" }` returns 201; note `id` and `dueAt`.
2. `POST /loans/{id}/renew` returns 200 with `dueAt` 14 days later and `isRenewed: true`.
3. `GET /members/m1/loans` shows the loan once, with the new `dueAt`.
4. `POST /loans/{id}/renew` again returns 400 with `Loan has already been renewed.`

See [contracts/renew-loan.md](./contracts/renew-loan.md) for response shapes.
