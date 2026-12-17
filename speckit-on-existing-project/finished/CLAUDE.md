# BookNest

A small community-library API for borrowing and returning books. ASP.NET Core minimal API on .NET 10. State is in memory only (a singleton `LoanService`, three books seeded in `Program.cs`).

## Endpoints

All in `src/BookNest/Program.cs`:

- `GET /books` - list books
- `GET /members/{memberId}/loans` - a member's active loans
- `POST /loans` - borrow, body `{ "bookId": 1, "memberId": "m1" }`; 201 on success, 400 with `{ "error": ... }` on failure
- `POST /loans/{id}/return` - return a loan; 200 on success, 400 with `{ "error": ... }` on failure

Keep endpoints thin: they only translate HTTP to `LoanService` calls.

## Business logic

All in `src/BookNest/Services/LoanService.cs`. Expected failures are returned as `LoanResult.Fail(message)`, not thrown.

- The book must exist and not already be on loan.
- A member can have at most 3 active loans (`MaxActiveLoansPerMember`).
- A loan is due 14 days after borrowing (`LoanDays`).
- A loan can only be returned if it exists and is still active.
- A loan is overdue if it is active and the current time is strictly after `DueAt`.

## Dates

- Get the current time from the injected `TimeProvider` (`_time.GetUtcNow()`). Never use `DateTime.Now`.
- Dates are stored as `DateTimeOffset`.
- Tests control time with `FakeTimeProvider` (`Microsoft.Extensions.TimeProvider.Testing`).

## Build and test

From the repo root:

```sh
dotnet build
dotnet test
dotnet run --project src/BookNest --urls http://localhost:5080
```

Port 5080 is the one `requests.http` expects.

Tests are xUnit, in `tests/BookNest.Tests/LoanServiceTests.cs`. Every business rule should have a test.

## Coding standards

@docs/coding-standards.md
