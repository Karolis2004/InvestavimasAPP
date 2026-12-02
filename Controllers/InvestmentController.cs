using Investavimas.Api.Data;
using Investavimas.Api.Dtos;
using Investavimas.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Controllers;

[ApiController]
[Route("api/companies/{companyId:int}/rounds/{roundId:int}/investments")]
[Produces("application/json")]
[Tags("Investments")]
public class InvestmentController(AppDbContext db) : ControllerBase
{
    /// <summary>Grąžina finansavimo etapo investicijų sąrašą.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <response code="200">Investicijų sąrašas.</response>
    /// <response code="404">Įmonė arba etapas nerasti.</response>
    [HttpGet]
    [ProducesResponseType<IEnumerable<InvestmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<InvestmentDto>>> GetAll(int companyId, int roundId)
    {
        if (!await RoundExists(companyId, roundId))
            return NotFound();

        var investments = await db.Investments
            .Where(i => i.FundingRoundId == roundId)
            .OrderBy(i => i.Id)
            .Select(i => ToDto(i))
            .ToListAsync();

        return Ok(investments);
    }

    /// <summary>Grąžina vieną investiciją.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <param name="investmentId">Investicijos Id.</param>
    /// <response code="200">Rasta investicija.</response>
    /// <response code="404">Įmonė, etapas arba investicija nerasti.</response>
    [HttpGet("{investmentId:int}")]
    [ProducesResponseType<InvestmentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvestmentDto>> Get(int companyId, int roundId, int investmentId)
    {
        var investment = await FindInvestment(companyId, roundId, investmentId);
        if (investment is null)
            return NotFound();

        return Ok(ToDto(investment));
    }

    /// <summary>Sukuria naują investiciją į finansavimo etapą.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <param name="dto">Naujos investicijos duomenys.</param>
    /// <response code="201">Investicija sukurta.</response>
    /// <response code="400">Neteisingas JSON formatas.</response>
    /// <response code="404">Įmonė arba etapas nerasti.</response>
    /// <response code="422">Duomenys nepraėjo validacijos.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<InvestmentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<InvestmentDto>> Create(int companyId, int roundId, CreateInvestmentDto dto)
    {
        if (!await RoundExists(companyId, roundId))
            return NotFound();

        var investment = new Investment
        {
            FundingRoundId = roundId,
            InvestorName = dto.InvestorName,
            Amount = dto.Amount,
            Comment = dto.Comment,
            InvestedAt = DateTime.UtcNow
        };

        db.Investments.Add(investment);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { companyId, roundId, investmentId = investment.Id }, ToDto(investment));
    }

    /// <summary>Atnaujina investiciją.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <param name="investmentId">Investicijos Id.</param>
    /// <param name="dto">Nauji investicijos duomenys.</param>
    /// <response code="200">Investicija atnaujinta.</response>
    /// <response code="400">Neteisingas JSON formatas.</response>
    /// <response code="404">Įmonė, etapas arba investicija nerasti.</response>
    /// <response code="422">Duomenys nepraėjo validacijos.</response>
    [HttpPut("{investmentId:int}")]
    [Consumes("application/json")]
    [ProducesResponseType<InvestmentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<InvestmentDto>> Update(int companyId, int roundId, int investmentId, UpdateInvestmentDto dto)
    {
        var investment = await FindInvestment(companyId, roundId, investmentId);
        if (investment is null)
            return NotFound();

        investment.InvestorName = dto.InvestorName;
        investment.Amount = dto.Amount;
        investment.Comment = dto.Comment;

        await db.SaveChangesAsync();
        return Ok(ToDto(investment));
    }

    /// <summary>Ištrina investiciją.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="roundId">Etapo Id.</param>
    /// <param name="investmentId">Investicijos Id.</param>
    /// <response code="204">Investicija ištrinta.</response>
    /// <response code="404">Įmonė, etapas arba investicija nerasti.</response>
    [HttpDelete("{investmentId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int companyId, int roundId, int investmentId)
    {
        var investment = await FindInvestment(companyId, roundId, investmentId);
        if (investment is null)
            return NotFound();

        db.Investments.Remove(investment);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private Task<bool> RoundExists(int companyId, int roundId) =>
        db.FundingRounds.AnyAsync(r => r.Id == roundId && r.CompanyId == companyId);

    private Task<Investment?> FindInvestment(int companyId, int roundId, int investmentId) =>
        db.Investments.FirstOrDefaultAsync(i =>
            i.Id == investmentId &&
            i.FundingRoundId == roundId &&
            i.FundingRound.CompanyId == companyId);

    private static InvestmentDto ToDto(Investment i) =>
        new(i.Id, i.FundingRoundId, i.InvestorName, i.Amount, i.Comment, i.InvestedAt);
}
