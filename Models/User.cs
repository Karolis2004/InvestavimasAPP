namespace Investavimas.Api.Models;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Investor;
    public DateTime CreatedAt { get; set; }

    public List<Investment> Investments { get; set; } = new();
}
