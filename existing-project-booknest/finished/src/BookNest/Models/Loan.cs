namespace BookNest.Models;

public class Loan
{
    public int Id { get; init; }
    public int BookId { get; init; }
    public string MemberId { get; init; } = "";
    public DateTimeOffset BorrowedAt { get; init; }
    public DateTimeOffset DueAt { get; set; }
    public DateTimeOffset? ReturnedAt { get; set; }
    public bool IsRenewed { get; set; }

    public bool IsActive => ReturnedAt is null;
}
