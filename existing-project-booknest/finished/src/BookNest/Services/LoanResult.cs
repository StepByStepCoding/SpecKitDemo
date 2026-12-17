using BookNest.Models;

namespace BookNest.Services;

public record LoanResult(bool Success, Loan? Loan, string? Error)
{
    public static LoanResult Ok(Loan loan) => new(true, loan, null);
    public static LoanResult Fail(string error) => new(false, null, error);
}
