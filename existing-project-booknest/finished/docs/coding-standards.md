# Coding standards

## Naming

- PascalCase for types, methods, properties and constants; camelCase for parameters and locals; `_camelCase` for private fields.
- File-scoped namespaces that match the folder: `BookNest.Models`, `BookNest.Services`. One main type per file in those folders.
- Immutable data is a positional `record` (`Book`, `LoanResult`). An entity whose state changes is a `class` (`Loan`).
- Business limits are named `public const` values on `LoanService` (`LoanDays`, `MaxActiveLoansPerMember`).

## Endpoints and LoanService

- Endpoints live in `Program.cs` and take `LoanService` as a handler parameter.
- An endpoint makes one `LoanService` call and maps the result to HTTP. It holds no business rules.
- Reads return the value directly. Commands return a `LoanResult`, which the endpoint turns into a status code.
- `LoanService` owns all state and rules, and knows nothing about HTTP.
- Request body records (`BorrowRequest`) are declared in `Program.cs`, below `app.Run()`.

## Error handling

- Expected failures return `LoanResult.Fail(message)`. Don't throw for them.
- Check preconditions first with early returns, and change state only after all checks pass.
- Error messages are full sentences ending in a period: `"Book not found."`
- Endpoints map success to `Results.Created` (new resource) or `Results.Ok`, and every failure to `Results.BadRequest(new { error = result.Error })`, including not found.

## Tests

- xUnit, against `LoanService` directly, in `tests/BookNest.Tests/LoanServiceTests.cs`.
- Every business rule has a test.
- Test names are sentences with underscores: `Borrow_fails_when_book_is_already_on_loan`.
- Build the service with the `CreateService()` helper. Arrange, act, assert, separated by blank lines.
- Control time with the `_time` field (`FakeTimeProvider`) and `_time.Advance(...)`. Never sleep or read the real clock.
- Failure tests assert both `Success` is false and the exact `Error` message.
