namespace Investavimas.Api.Models;

public class Investment
{
    public int Id { get; set; }
    public string InvestorName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Comment { get; set; }
    public DateTime InvestedAt { get; set; }

    public int FundingRoundId { get; set; }
    public FundingRound FundingRound { get; set; } = null!;

    public int? UserId { get; set; }
    public User? User { get; set; }
}
