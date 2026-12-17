# Research: Renew a Borrowed Book

There were no NEEDS CLARIFICATION items. Three small design decisions:

## 1. Where to record that a loan was renewed

- **Decision**: `bool IsRenewed` property on `Loan`, default `false`.
- **Rationale**: The spec says the loan records whether it has been renewed. `Loan` is already the mutable entity.
- **Alternatives considered**: A `HashSet<int>` of renewed ids in `LoanService` (splits one loan's state in two); a `RenewalCount` integer (more general than "once per loan" needs).

## 2. Order of precondition checks

- **Decision**: exists, then active, then not overdue, then not already renewed. All checks run before any state changes.
- **Rationale**: Matches the order of FR-004 to FR-007 and the early-return style of `Return`. A loan that is both renewed and past its new due date reports "Loan is overdue."
- **Alternatives considered**: Checking "already renewed" before "overdue", which would report the permanent reason first. Nothing in the spec calls for it.

## 3. How to compute overdue and the new due date

- **Decision**: Call the existing `IsOverdue(loan)`; set `DueAt = DueAt.AddDays(LoanDays)`.
- **Rationale**: Reuses the strictly-after rule and the existing 14-day constant. FR-010 then holds with no change to `IsOverdue`.
- **Alternatives considered**: A separate `RenewalDays` constant (the spec fixes renewal to the same period); `now + 14 days` (contradicts FR-002).
