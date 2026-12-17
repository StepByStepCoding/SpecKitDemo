# BookNest (sample app for the "Spec Kit on an Existing Project" episode)

A made-up community-library API: borrow and return books. It is the "existing project" the episode adds Spec Kit to.

House rules (the episode's constitution is discovered from these):
- Endpoints in Program.cs stay thin; business rules live in Services/LoanService.cs.
- Dates come from TimeProvider, never DateTime.Now.
- Every business rule has an xUnit test.

Run: `dotnet test` from this folder (8 tests at baseline).

Before recording, copy this folder somewhere outside the YouTube workspace (for example C:\Demos\BookNest), then `git init`, `git add .`, `git commit -m "BookNest baseline"`. Spec Kit is added to that copy, not this one.
