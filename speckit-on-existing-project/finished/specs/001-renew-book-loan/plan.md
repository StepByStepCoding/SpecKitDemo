# Implementation Plan: Renew a Borrowed Book

**Branch**: `001-renew-book-loan` (feature id; working tree is on `main`) | **Date**: 2026-12-16 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `specs/001-renew-book-loan/spec.md`

## Summary

Let a member renew an active loan once, before it is overdue, moving `DueAt` 14 days past the existing due date. One new method `LoanService.Renew(int loanId)`, one new endpoint `POST /loans/{id}/renew`, one new property `Loan.IsRenewed`, and new tests in their own file.

## Technical Context

**Language/Version**: C# on .NET 10

**Primary Dependencies**: ASP.NET Core minimal API; no new packages

**Storage**: In memory, in the singleton `LoanService`

**Testing**: xUnit with `FakeTimeProvider`

**Target Platform**: ASP.NET Core web server

**Project Type**: web-service

**Performance Goals**: N/A

**Constraints**: Keep it small: reuse `LoanService`, one new method, one new endpoint, tests in their own file

**Scale/Scope**: Small community library; 2 new/changed behaviors in 3 existing or new source files plus 1 test file

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-checked after Phase 1 design: no change.*

| Principle | Status | How |
|---|---|---|
| I. Business rules in LoanService | PASS | All checks in `Renew`; the endpoint makes one call and maps the result |
| II. Dates from TimeProvider | PASS | Overdue check reuses `IsOverdue`, which uses `_time.GetUtcNow()` |
| III. Expected failures are results | PASS | All four refusals return `LoanResult.Fail`, mapped to 400 |
| IV. Every rule has a test | PASS | Tests listed in [quickstart.md](./quickstart.md) |
| V. Tests not bent to pass | PASS | `LoanServiceTests.cs` is not touched |

## Project Structure

### Documentation (this feature)

```text
specs/001-renew-book-loan/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── renew-loan.md
└── tasks.md             # created later by /speckit-tasks
```

### Source Code (repository root)

```text
src/BookNest/
├── Models/Loan.cs              # edit: add IsRenewed
├── Services/LoanService.cs     # edit: add Renew(int loanId)
└── Program.cs                  # edit: add POST /loans/{id:int}/renew

tests/BookNest.Tests/
├── LoanServiceTests.cs         # untouched
└── LoanRenewalTests.cs         # new
```

**Structure Decision**: Existing single API project plus its test project. No new folders, projects or types outside the test class.

## Complexity Tracking

No constitution violations.

One deliberate deviation from a lower-precedence convention: `docs/coding-standards.md` and `CLAUDE.md` place tests in `LoanServiceTests.cs`. Renewal tests go in `LoanRenewalTests.cs`, as explicitly requested for this feature. They follow all other test conventions.
