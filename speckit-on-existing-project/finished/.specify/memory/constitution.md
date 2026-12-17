<!--
Sync Impact Report (remove before committing)
- Version change: none (unfilled template) → 1.0.0
- Modified principles: none (initial adoption)
- Added: Principles I-V, Technical Constraints, Development Workflow, Governance
- Removed: none
- Deferred TODOs: none
-->
# BookNest Constitution

## Core Principles

### I. Business Rules Live in LoanService
All business rules MUST be implemented in `LoanService`. Endpoints in `Program.cs` MUST only
translate HTTP to `LoanService` calls. This keeps every rule in one place, testable without HTTP.

### II. Dates Come from TimeProvider
The current time MUST come from the injected `TimeProvider` (`_time.GetUtcNow()`). `DateTime.Now`
and other direct clock reads are forbidden. Stored dates MUST be `DateTimeOffset`. Tests MUST
control time with `FakeTimeProvider`, so date rules are deterministic.

### III. Expected Failures Are Results
Expected business failures (unknown book, loan limit, already returned) MUST be returned as
`LoanResult.Fail(message)`, not thrown. Endpoints MUST map them to 400 with `{ "error": ... }`.

### IV. Every Business Rule Has a Test
Every new or changed business rule MUST have an xUnit test against `LoanService`.

### V. Tests Are Not Bent to Pass (NON-NEGOTIABLE)
A test MUST NOT be changed, weakened, skipped, or deleted just to make it pass. If a test fails,
fix the code. The 8 tests in `LoanServiceTests.cs` as of commit `c2c3e49` MUST stay unchanged.
New tests are added alongside them.

## Technical Constraints

- ASP.NET Core minimal API on .NET 10; tests in xUnit.
- State is in memory, held by a singleton `LoanService`. Adding persistence MUST be an explicit
  requirement in a feature spec.

## Development Workflow

- `dotnet build` and `dotnet test` MUST both succeed before work is considered done.
- If a requirement conflicts with one of the 8 protected tests, work MUST stop and the conflict
  MUST be raised with the user.

## Governance

This constitution supersedes other project practices. Plans and reviews MUST check compliance.
Amendments require user approval and a version bump: MAJOR for removing or redefining a
principle, MINOR for adding or materially expanding one, PATCH for wording and clarifications.

**Version**: 1.0.0 | **Ratified**: 2026-12-16 | **Last Amended**: 2026-12-16
