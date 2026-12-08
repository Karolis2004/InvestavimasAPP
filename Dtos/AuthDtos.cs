using System.ComponentModel.DataAnnotations;

namespace Investavimas.Api.Dtos;

public record RegisterDto(
    [Required, StringLength(50, MinimumLength = 3), RegularExpression("^[a-zA-Z0-9_.-]+$", ErrorMessage = "Vartotojo vardas gali turėti tik raides, skaičius ir _ . - simbolius.")] string UserName,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

public record LoginDto(
    [Required] string UserName,
    [Required] string Password);

public record AuthResponseDto(string AccessToken, string TokenType, DateTime ExpiresAt, UserDto User);

public record UserDto(int Id, string UserName, string Role, DateTime CreatedAt);
