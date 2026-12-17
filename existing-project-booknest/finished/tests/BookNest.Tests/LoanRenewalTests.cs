using Microsoft.Extensions.Time.Testing;
using BookNest.Models;
using BookNest.Services;
using Xunit;

namespace BookNest.Tests;

public class LoanRenewalTests
{
    private readonly FakeTimeProvider _time =
        new(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));

    private LoanService CreateService() => new(_time, new[]
    {
        new Book(1, "Book One", "Author A"),
        new Book(2, "Book Two", "Author B"),
        new Book(3, "Book Three", "Author C")
    });

    [Fact]
    public void Renew_sets_due_date_14_days_after_the_existing_due_date()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        var (id, borrowedAt, dueAt) = (loan.Id, loan.BorrowedAt, loan.DueAt);
        _time.Advance(TimeSpan.FromDays(9));

        var result = service.Renew(id);

        Assert.True(result.Success);
        Assert.Equal(id, result.Loan!.Id);
        Assert.Equal(1, result.Loan.BookId);
        Assert.Equal("m1", result.Loan.MemberId);
        Assert.Equal(borrowedAt, result.Loan.BorrowedAt);
        Assert.Equal(dueAt.AddDays(14), result.Loan.DueAt);
        Assert.True(result.Loan.IsRenewed);
    }

    [Fact]
    public void Renew_succeeds_at_exactly_the_due_date()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        _time.Advance(loan.DueAt - _time.GetUtcNow());

        var result = service.Renew(loan.Id);

        Assert.True(result.Success);
    }

    [Fact]
    public void Renew_does_not_count_as_another_loan()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        service.Borrow(2, "m1");
        service.Borrow(3, "m1");
        var dueAt = loan.DueAt;

        var result = service.Renew(loan.Id);

        Assert.True(result.Success);
        var active = service.ActiveLoansFor("m1");
        Assert.Equal(3, active.Count);
        var listed = Assert.Single(active, l => l.Id == loan.Id);
        Assert.Equal(dueAt.AddDays(14), listed.DueAt);
    }

    [Fact]
    public void Renew_fails_for_unknown_loan()
    {
        var service = CreateService();

        var result = service.Renew(99);

        Assert.False(result.Success);
        Assert.Equal("Loan not found.", result.Error);
    }

    [Fact]
    public void Renew_fails_when_loan_is_already_returned()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        service.Return(loan.Id);
        var (dueAt, returnedAt) = (loan.DueAt, loan.ReturnedAt);

        var result = service.Renew(loan.Id);

        Assert.False(result.Success);
        Assert.Equal("Loan is already returned.", result.Error);
        Assert.Equal(dueAt, loan.DueAt);
        Assert.Equal(returnedAt, loan.ReturnedAt);
        Assert.False(loan.IsRenewed);
    }

    [Fact]
    public void Renewed_loan_is_overdue_only_after_the_new_due_date()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        Assert.True(service.Renew(loan.Id).Success);

        _time.Advance(loan.DueAt - _time.GetUtcNow());
        var overdueAtDueDate = service.IsOverdue(loan);
        _time.Advance(TimeSpan.FromTicks(1));
        var overdueJustAfter = service.IsOverdue(loan);

        Assert.False(overdueAtDueDate);
        Assert.True(overdueJustAfter);
    }

    [Fact]
    public void Renew_fails_when_loan_has_already_been_renewed()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        Assert.True(service.Renew(loan.Id).Success);
        var dueAt = loan.DueAt;

        var result = service.Renew(loan.Id);

        Assert.False(result.Success);
        Assert.Equal("Loan has already been renewed.", result.Error);
        Assert.Equal(dueAt, loan.DueAt);
        Assert.True(loan.IsRenewed);
    }

    [Fact]
    public void Renew_fails_when_loan_is_overdue()
    {
        var service = CreateService();
        var loan = service.Borrow(1, "m1").Loan!;
        var dueAt = loan.DueAt;
        _time.Advance(dueAt - _time.GetUtcNow() + TimeSpan.FromTicks(1));

        var result = service.Renew(loan.Id);

        Assert.False(result.Success);
        Assert.Equal("Loan is overdue.", result.Error);
        Assert.Equal(dueAt, loan.DueAt);
        Assert.False(loan.IsRenewed);
    }
}
