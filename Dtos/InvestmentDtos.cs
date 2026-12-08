using System.ComponentModel.DataAnnotations;

namespace Investavimas.Api.Dtos;

public record InvestmentDto(int Id, int FundingRoundId, string InvestorName, decimal Amount, string? Comment, DateTime InvestedAt, int? UserId);

public record CreateInvestmentDto(
    [Required, StringLength(100, MinimumLength = 2)] string InvestorName,
    [Range(typeof(decimal), "0.01", "1000000000")] decimal Amount,
    [StringLength(500)] string? Comment);

public record UpdateInvestmentDto(
    [Required, StringLength(100, MinimumLength = 2)] string InvestorName,
    [Range(typeof(decimal), "0.01", "1000000000")] decimal Amount,
    [StringLength(500)] string? Comment);
