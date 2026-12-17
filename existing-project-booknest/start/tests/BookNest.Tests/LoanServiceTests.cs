using Microsoft.Extensions.Time.Testing;
using BookNest.Models;
using BookNest.Services;
using Xunit;

namespace BookNest.Tests;

public class LoanServiceTests
{
    private readonly FakeTimeProvider _time =
        new(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));

    private LoanService CreateService() => new(_time, new[]
    {
        new Book(1, "Book One", "Author A"),
        new Book(2, "Book Two", "Author B"),
        new Book(3, "Book Three", "Author C"),
        new Book(4, "Book Four", "Author D")
    });

    [Fact]
    public void Borrow_sets_due_date_fourteen_days_out()
    {
        var service = CreateService();

        var result = service.Borrow(1, "m1");

        Assert.True(result.Success);
        Assert.Equal(_time.GetUtcNow().AddDays(14), result.Loan!.DueAt);
    }

    [Fact]
    public void Borrow_fails_for_unknown_book()
    {
        var result = CreateService().Borrow(99, "m1");

        Assert.False(result.Success);
        Assert.Equal("Book not found.", result.Error);
    }

    [Fact]
    public void Borrow_fails_when_book_is_already_on_loan()
    {
        var service = CreateService();
        service.Borrow(1, "m1");

        var result = service.Borrow(1, "m2");

        Assert.False(result.Success);
        Assert.Equal("Book is already on loan.", result.Error);
    }

    [Fact]
    public void Borrow_fails_when_member_has_three_active_loans()
    {
        var service = CreateService();
        service.Borrow(1, "m1");
        service.Borrow(2, "m1");
        service.Borrow(3, "m1");

        var result = service.Borrow(4, "m1");

        Assert.False(result.Success);
        Assert.Equal("Member has reached the loan limit.", result.Error);
    }

    [Fact]
    public void Return_marks_the_loan_returned()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;

        var result = service.Return(loan.Id);

        Assert.True(result.Success);
        Assert.False(result.Loan!.IsActive);
    }

    [Fact]
    public void Return_fails_when_already_returned()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        service.Return(loan.Id);

        var result = service.Return(loan.Id);

        Assert.False(result.Success);
        Assert.Equal("Loan is already returned.", result.Error);
    }

    [Fact]
    public void Loan_is_overdue_after_the_due_date()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;

        _time.Advance(TimeSpan.FromDays(15));

        Assert.True(service.IsOverdue(loan));
    }

    [Fact]
    public void Loan_is_not_overdue_on_the_due_date()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;

        _time.Advance(TimeSpan.FromDays(14));

        Assert.False(service.IsOverdue(loan));
    }
}
