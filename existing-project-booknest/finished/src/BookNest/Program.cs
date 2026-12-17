using BookNest.Models;
using BookNest.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(sp => new LoanService(
    sp.GetRequiredService<TimeProvider>(),
    new[]
    {
        new Book(1, "The Pragmatic Programmer", "Hunt & Thomas"),
        new Book(2, "Clean Code", "Robert C. Martin"),
        new Book(3, "Refactoring", "Martin Fowler")
    }));

var app = builder.Build();

// Endpoints stay thin: they translate HTTP to LoanService calls.
app.MapGet("/books", (LoanService loans) => loans.Books);

app.MapGet("/members/{memberId}/loans", (string memberId, LoanService loans) =>
    loans.ActiveLoansFor(memberId));

app.MapPost("/loans", (BorrowRequest request, LoanService loans) =>
{
    var result = loans.Borrow(request.BookId, request.MemberId);
    return result.Success
        ? Results.Created($"/loans/{result.Loan!.Id}", result.Loan)
        : Results.BadRequest(new { error = result.Error });
});

app.MapPost("/loans/{id:int}/return", (int id, LoanService loans) =>
{
    var result = loans.Return(id);
    return result.Success
        ? Results.Ok(result.Loan)
        : Results.BadRequest(new { error = result.Error });
});

app.MapPost("/loans/{id:int}/renew", (int id, LoanService loans) =>
{
    var result = loans.Renew(id);
    return result.Success
        ? Results.Ok(result.Loan)
        : Results.BadRequest(new { error = result.Error });
});

app.Run();

public record BorrowRequest(int BookId, string MemberId);

public partial class Program;
