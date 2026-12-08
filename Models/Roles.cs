namespace Investavimas.Api.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Investor = "Investor";

    public const string AdminOrInvestor = Admin + "," + Investor;
}
