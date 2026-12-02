namespace Investavimas.Api.Models;

public class FundingRound
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TargetAmount { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime CreatedAt { get; set; }

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    public List<Investment> Investments { get; set; } = new();
}
