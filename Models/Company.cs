namespace Investavimas.Api.Models;

public class Company
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Industry { get; set; } = string.Empty;
    public int FoundedYear { get; set; }
    public DateTime CreatedAt { get; set; }

    public string? WebsiteUrl { get; set; }

    public List<FundingRound> FundingRounds { get; set; } = new();
}
