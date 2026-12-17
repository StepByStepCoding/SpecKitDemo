# Tasks: Renew a Borrowed Book

**Input**: [spec.md](./spec.md), [plan.md](./plan.md), [data-model.md](./data-model.md), [contracts/renew-loan.md](./contracts/renew-loan.md), [research.md](./research.md), [quickstart.md](./quickstart.md)

All new tests go in `tests/BookNest.Tests/LoanRenewalTests.cs`. Do not touch `tests/BookNest.Tests/LoanServiceTests.cs`. No setup needed: the projects and packages already exist.

## Phase 1: Foundational (so the tests compile)

- [X] T001 Add `IsRenewed` to `src/BookNest/Models/Loan.cs` (see data-model.md `Loan.IsRenewed`) and a stub `public LoanResult Renew(int loanId) => LoanResult.Fail("Not implemented.");` to `src/BookNest/Services/LoanService.cs`

## Phase 2: Tests first

**Write all three and run `dotnet test`: they must fail before any renewal logic is written.**

- [X] T002 [US1] New due date: create `tests/BookNest.Tests/LoanRenewalTests.cs` (own `_time` field and `CreateService()` helper, as in `LoanServiceTests.cs`) with `Renew_sets_due_date_14_days_after_the_existing_due_date`: borrow, advance 9 days, renew; assert success, same `Id`, `BookId`, `MemberId`, `BorrowedAt`, `DueAt` = old `DueAt` + 14 days, `IsRenewed` true
- [X] T003 [US2] Second renewal: add `Renew_fails_when_loan_has_already_been_renewed` to `tests/BookNest.Tests/LoanRenewalTests.cs`: renew once (assert success), renew again; assert failure with `"Loan has already been renewed."`, and `DueAt` and `IsRenewed` unchanged by the second call
- [X] T004 [US2] Overdue book: add `Renew_fails_when_loan_is_overdue` to `tests/BookNest.Tests/LoanRenewalTests.cs`: borrow, advance to 1 tick after `DueAt`, renew; assert failure with `"Loan is overdue."`, `DueAt` unchanged, `IsRenewed` false

## Phase 3: User Story 1 - Extend an active loan (P1, MVP)

**Independent test**: borrow, renew before the due date, see the same loan listed once with the later due date.

- [X] T005 [US1] Replace the stub in `src/BookNest/Services/LoanService.cs` with the success path (loan lookup as in `Return`; update data-model.md `Loan.DueAt` and `Loan.IsRenewed`, per research.md decision 3); T002 passes
- [X] T006 [US1] Add tests to `tests/BookNest.Tests/LoanRenewalTests.cs` for renewing at exactly `DueAt`, and renewing with 3 active loans (still 3, renewed loan listed once with its new `DueAt`)
- [X] T007 [P] [US1] Add `POST /loans/{id:int}/renew` to `src/BookNest/Program.cs` per contracts/renew-loan.md: one `Renew` call, 200 on success, 400 with `{ error }` on failure

## Phase 4: User Story 2 - Refuse a renewal that is not allowed (P2)

**Independent test**: each of the four refusals returns its own message and leaves the loan unchanged.

- [X] T008 [US2] Add tests to `tests/BookNest.Tests/LoanRenewalTests.cs` for an unknown id (`"Loan not found."`), a returned loan (`"Loan is already returned."`, loan unchanged), and a renewed loan being not overdue at its new `DueAt` but overdue 1 tick later
- [X] T009 [US2] Add the four precondition checks to `Renew` in `src/BookNest/Services/LoanService.cs`, before any state change, in the order given in data-model.md "Validation rules"; T003, T004 and T008 pass

## Phase 5: Polish

- [ ] T010 Run `dotnet build` and `dotnet test` (all pass, the 8 existing tests unmodified), then the manual HTTP steps in `specs/001-renew-book-loan/quickstart.md`

## Dependencies and strategy

- Order: T001 → T002-T004 → US1 → US2 → T010. US2 builds on the `Renew` method from US1.
- Parallel: only T007, which can run alongside T006 once T005 is done. The test tasks share one file.
- MVP: through T007 shows renewal working, but it has no refusals yet, so don't ship before T009.
