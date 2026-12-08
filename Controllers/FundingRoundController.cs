using System.ComponentModel;
using Investavimas.Api.Data;
using Investavimas.Api.Dtos;
using Investavimas.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Controllers;

[ApiController]
[Route("api/companies/{companyId:int}/rounds")]
[Produces("application/json")]
[Tags("Funding rounds")]
public class FundingRoundController(AppDbContext db) : ControllerBase
{
    [EndpointSummary("Grąžina įmonės finansavimo etapų sąrašą.")]
    [HttpGet]
    [ProducesResponseType<IEnumerable<FundingRoundDto>>(StatusCodes.Status200OK, Description = "Etapų sąrašas.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė nerasta.")]
    public async Task<ActionResult<IEnumerable<FundingRoundDto>>> GetAll([Description("Įmonės Id.")] int companyId)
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

    [EndpointSummary("Grąžina vieną įmonės finansavimo etapą.")]
    [HttpGet("{roundId:int}")]
    [ProducesResponseType<FundingRoundDto>(StatusCodes.Status200OK, Description = "Rastas etapas.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė arba etapas nerasti.")]
    public async Task<ActionResult<FundingRoundDto>> Get([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId)
    {
        var round = await FindRound(companyId, roundId);
        if (round is null)
            return NotFound();

        return Ok(ToDto(round));
    }

    [EndpointSummary("Sukuria naują finansavimo etapą įmonei.")]
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Veiksmas leidžiamas tik administratoriui.")]
    [Consumes("application/json")]
    [ProducesResponseType<FundingRoundDto>(StatusCodes.Status201Created, Description = "Etapas sukurtas.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė nerasta.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<FundingRoundDto>> Create([Description("Įmonės Id.")] int companyId, [Description("Naujo etapo duomenys.")] CreateFundingRoundDto dto)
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

    [EndpointSummary("Atnaujina finansavimo etapą.")]
    [HttpPut("{roundId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Veiksmas leidžiamas tik administratoriui.")]
    [Consumes("application/json")]
    [ProducesResponseType<FundingRoundDto>(StatusCodes.Status200OK, Description = "Etapas atnaujintas.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė arba etapas nerasti.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<FundingRoundDto>> Update([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId, [Description("Nauji etapo duomenys.")] UpdateFundingRoundDto dto)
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

    [EndpointSummary("Ištrina finansavimo etapą kartu su jo investicijomis.")]
    [HttpDelete("{roundId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Veiksmas leidžiamas tik administratoriui.")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Etapas ištrintas.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė arba etapas nerasti.")]
    public async Task<IActionResult> Delete([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId)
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
