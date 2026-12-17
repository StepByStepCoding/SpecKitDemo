using BookNest.Models;

namespace BookNest.Services;

// House rules: business rules live here, endpoints stay thin,
// and dates always come from TimeProvider (never DateTime.Now).
public class LoanService
{
    public const int LoanDays = 14;
    public const int MaxActiveLoansPerMember = 3;

    private readonly TimeProvider _time;
    private readonly List<Book> _books;
    private readonly List<Loan> _loans = new();
    private int _nextLoanId = 1;

    public LoanService(TimeProvider time, IEnumerable<Book> books)
    {
        _time = time;
        _books = books.ToList();
    }

    public IReadOnlyList<Book> Books => _books;

    public IReadOnlyList<Loan> ActiveLoansFor(string memberId) =>
        _loans.Where(l => l.MemberId == memberId && l.IsActive).ToList();

    public LoanResult Borrow(int bookId, string memberId)
    {
        if (_books.All(b => b.Id != bookId))
            return LoanResult.Fail("Book not found.");

        if (_loans.Any(l => l.BookId == bookId && l.IsActive))
            return LoanResult.Fail("Book is already on loan.");

        if (ActiveLoansFor(memberId).Count >= MaxActiveLoansPerMember)
            return LoanResult.Fail("Member has reached the loan limit.");

        var now = _time.GetUtcNow();
        var loan = new Loan
        {
            Id = _nextLoanId++,
            BookId = bookId,
            MemberId = memberId,
            BorrowedAt = now,
            DueAt = now.AddDays(LoanDays)
        };
        _loans.Add(loan);
        return LoanResult.Ok(loan);
    }

    public LoanResult Return(int loanId)
    {
        var loan = _loans.FirstOrDefault(l => l.Id == loanId);
        if (loan is null)
            return LoanResult.Fail("Loan not found.");

        if (!loan.IsActive)
            return LoanResult.Fail("Loan is already returned.");

        loan.ReturnedAt = _time.GetUtcNow();
        return LoanResult.Ok(loan);
    }

    public LoanResult Renew(int loanId)
    {
        var loan = _loans.FirstOrDefault(l => l.Id == loanId);
        if (loan is null)
            return LoanResult.Fail("Loan not found.");

        if (!loan.IsActive)
            return LoanResult.Fail("Loan is already returned.");

        if (IsOverdue(loan))
            return LoanResult.Fail("Loan is overdue.");

        if (loan.IsRenewed)
            return LoanResult.Fail("Loan has already been renewed.");

        loan.DueAt = loan.DueAt.AddDays(LoanDays);
        loan.IsRenewed = true;
        return LoanResult.Ok(loan);
    }

    public bool IsOverdue(Loan loan) =>
        loan.IsActive && _time.GetUtcNow() > loan.DueAt;
}
