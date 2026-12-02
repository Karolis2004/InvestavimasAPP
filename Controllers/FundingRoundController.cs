using Investavimas.Api.Data;
using Investavimas.Api.Dtos;
using Investavimas.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Controllers;

[ApiController]
[Route("api/companies/{companyId:int}/rounds")]
[Produces("application/json")]
[Tags("Funding rounds")]
public class FundingRoundController(AppDbContext db) : ControllerBase
{
    /// <summary>Grąžina įmonės finansavimo etapų sąrašą.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <response code="200">Etapų sąrašas.</response>
    /// <response code="404">Įmonė nerasta.</response>
    [HttpGet]
    [ProducesResponseType<IEnumerable<FundingRoundDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<FundingRoundDto>>> GetAll(int companyId)
    {
        if (!await db.Companies.AnyAsync(c => c.Id == companyId))
            return NotFound();

        var rounds = await db.FundingRounds
            .Where(r => r.CompanyId == companyId)
            .OrderBy(r => r.Id)
            .Select(r => ToDto(r))
            .ToListAsync();

        return Ok(rounds);
    }

    /// <summary>Grąžina vieną įmonės finansavimo etapą.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <response code="200">Rastas etapas.</response>
    /// <response code="404">Įmonė arba etapas nerasti.</response>
    [HttpGet("{roundId:int}")]
    [ProducesResponseType<FundingRoundDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FundingRoundDto>> Get(int companyId, int roundId)
    {
        var round = await FindRound(companyId, roundId);
        if (round is null)
            return NotFound();

        return Ok(ToDto(round));
    }

    /// <summary>Sukuria naują finansavimo etapą įmonei.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="dto">Naujo etapo duomenys.</param>
    /// <response code="201">Etapas sukurtas.</response>
    /// <response code="400">Neteisingas JSON formatas.</response>
    /// <response code="404">Įmonė nerasta.</response>
    /// <response code="422">Duomenys nepraėjo validacijos.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<FundingRoundDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<FundingRoundDto>> Create(int companyId, CreateFundingRoundDto dto)
    {
        if (!await db.Companies.AnyAsync(c => c.Id == companyId))
            return NotFound();

        var round = new FundingRound
        {
            CompanyId = companyId,
            Name = dto.Name,
            TargetAmount = dto.TargetAmount,
            Deadline = dto.Deadline,
            CreatedAt = DateTime.UtcNow
        };

        db.FundingRounds.Add(round);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { companyId, roundId = round.Id }, ToDto(round));
    }

    /// <summary>Atnaujina finansavimo etapą.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <param name="dto">Nauji etapo duomenys.</param>
    /// <response code="200">Etapas atnaujintas.</response>
    /// <response code="400">Neteisingas JSON formatas.</response>
    /// <response code="404">Įmonė arba etapas nerasti.</response>
    /// <response code="422">Duomenys nepraėjo validacijos.</response>
    [HttpPut("{roundId:int}")]
    [Consumes("application/json")]
    [ProducesResponseType<FundingRoundDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<FundingRoundDto>> Update(int companyId, int roundId, UpdateFundingRoundDto dto)
    {
        var round = await FindRound(companyId, roundId);
        if (round is null)
            return NotFound();

        round.Name = dto.Name;
        round.TargetAmount = dto.TargetAmount;
        round.Deadline = dto.Deadline;

        await db.SaveChangesAsync();
        return Ok(ToDto(round));
    }

    /// <summary>Ištrina finansavimo etapą kartu su jo investicijomis.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <response code="204">Etapas ištrintas.</response>
    /// <response code="404">Įmonė arba etapas nerasti.</response>
    [HttpDelete("{roundId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int companyId, int roundId)
    {
        var round = await FindRound(companyId, roundId);
        if (round is null)
            return NotFound();

        db.FundingRounds.Remove(round);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private Task<FundingRound?> FindRound(int companyId, int roundId) =>
        db.FundingRounds.FirstOrDefaultAsync(r => r.Id == roundId && r.CompanyId == companyId);

    private static FundingRoundDto ToDto(FundingRound r) =>
        new(r.Id, r.CompanyId, r.Name, r.TargetAmount, r.Deadline, r.CreatedAt);
}
