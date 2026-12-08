using System.ComponentModel;
using Investavimas.Api.Auth;
using Investavimas.Api.Data;
using Investavimas.Api.Dtos;
using Investavimas.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[Tags("Auth")]
public class AuthController(AppDbContext db, TokenService tokens, IPasswordHasher<User> hasher) : ControllerBase
{
    [EndpointSummary("Užregistruoja naują vartotoją su role Investor.")]
    [HttpPost("register")]
    [Consumes("application/json")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status201Created, Description = "Vartotojas sukurtas. Grąžinamas prisijungimo žetonas.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, Description = "Toks vartotojo vardas jau užimtas.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<AuthResponseDto>> Register([Description("Vartotojo vardas ir slaptažodis.")] RegisterDto dto)
    {
        if (await db.Users.AnyAsync(u => u.UserName == dto.UserName))
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Toks vartotojo vardas jau užimtas.");

        var user = new User
        {
            UserName = dto.UserName,
            Role = Roles.Investor,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = hasher.HashPassword(user, dto.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Me), null, CreateAuthResponse(user));
    }

    [EndpointSummary("Prisijungia ir grąžina JWT žetoną.")]
    [HttpPost("login")]
    [Consumes("application/json")]
    [ProducesResponseType<AuthResponseDto>(StatusCodes.Status200OK, Description = "Prisijungta. Grąžinamas žetonas, kurį reikia siųsti antraštėje Authorization: Bearer {žetonas}.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Neteisingas vartotojo vardas arba slaptažodis.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<AuthResponseDto>> Login([Description("Vartotojo vardas ir slaptažodis.")] LoginDto dto)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.UserName == dto.UserName);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Neteisingas vartotojo vardas arba slaptažodis.");

        return Ok(CreateAuthResponse(user));
    }

    [EndpointSummary("Grąžina prisijungusio vartotojo informaciją.")]
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK, Description = "Vartotojo duomenys.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    public async Task<ActionResult<UserDto>> Me()
    {
        var userId = User.GetUserId();
        var user = await db.Users.FindAsync(userId);
        if (user is null)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Vartotojas nebeegzistuoja.");

        return Ok(ToDto(user));
    }

    private AuthResponseDto CreateAuthResponse(User user)
    {
        var (token, expiresAt) = tokens.CreateToken(user);
        return new AuthResponseDto(token, "Bearer", expiresAt, ToDto(user));
    }

    private static UserDto ToDto(User u) => new(u.Id, u.UserName, u.Role, u.CreatedAt);
}
