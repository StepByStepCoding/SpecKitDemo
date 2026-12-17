# Data Model: Renew a Borrowed Book

## Loan (existing class, one new property)

| Field | Type | Change |
|---|---|---|
| `Id`, `BookId`, `MemberId`, `BorrowedAt` | unchanged | Not modified by renewal |
| `DueAt` | `DateTimeOffset` | Increased by `LoanDays` on a successful renewal |
| `ReturnedAt` | `DateTimeOffset?` | Not modified by renewal |
| `IsRenewed` | `bool` | **New.** `false` when borrowed, `true` after a successful renewal |

## Validation rules

Checked in this order; the first failure wins and nothing is changed.

1. Loan exists, else `"Loan not found."`
2. Loan is active, else `"Loan is already returned."`
3. Loan is not overdue, else `"Loan is overdue."`
4. `IsRenewed` is `false`, else `"Loan has already been renewed."`

## State transitions

```text
Active, not renewed  --renew (now <= DueAt)-->  Active, renewed (DueAt + 14 days)
Active, not renewed  --return-->                Returned
Active, renewed      --return-->                Returned
```

A renewal does not create a loan, so the active-loan count for the 3-loan limit is unaffected.
