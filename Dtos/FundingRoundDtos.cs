using System.ComponentModel.DataAnnotations;

namespace Investavimas.Api.Dtos;

public record FundingRoundDto(int Id, int CompanyId, string Name, decimal TargetAmount, DateTime Deadline, DateTime CreatedAt);

public record CreateFundingRoundDto(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Range(typeof(decimal), "1", "1000000000")] decimal TargetAmount,
    [Required] DateTime Deadline);

public record UpdateFundingRoundDto(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Range(typeof(decimal), "1", "1000000000")] decimal TargetAmount,
    [Required] DateTime Deadline);
