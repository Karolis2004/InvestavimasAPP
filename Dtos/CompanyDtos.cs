using System.ComponentModel.DataAnnotations;

namespace Investavimas.Api.Dtos;

public record CompanyDto(int Id, string Name, string? Description, string Industry, int FoundedYear, DateTime CreatedAt);

public record CreateCompanyDto(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(1000)] string? Description,
    [Required, StringLength(50)] string Industry,
    [Range(1800, 2100)] int FoundedYear);

public record UpdateCompanyDto(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [StringLength(1000)] string? Description,
    [Required, StringLength(50)] string Industry,
    [Range(1800, 2100)] int FoundedYear);
