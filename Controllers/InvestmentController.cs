using System.ComponentModel;
using Investavimas.Api.Auth;
using Investavimas.Api.Data;
using Investavimas.Api.Dtos;
using Investavimas.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Controllers;

[ApiController]
[Route("api/companies/{companyId:int}/rounds/{roundId:int}/investments")]
[Produces("application/json")]
[Tags("Investments")]
public class InvestmentController(AppDbContext db) : ControllerBase
{
    [EndpointSummary("Grąžina finansavimo etapo investicijų sąrašą.")]
    [HttpGet]
    [ProducesResponseType<IEnumerable<InvestmentDto>>(StatusCodes.Status200OK, Description = "Investicijų sąrašas.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė arba etapas nerasti.")]
    public async Task<ActionResult<IEnumerable<InvestmentDto>>> GetAll([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId)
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

    [EndpointSummary("Grąžina vieną investiciją.")]
    [HttpGet("{investmentId:int}")]
    [ProducesResponseType<InvestmentDto>(StatusCodes.Status200OK, Description = "Rasta investicija.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė, etapas arba investicija nerasti.")]
    public async Task<ActionResult<InvestmentDto>> Get([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId, [Description("Investicijos Id.")] int investmentId)
    {
        var investment = await FindInvestment(companyId, roundId, investmentId);
        if (investment is null)
            return NotFound();

        return Ok(ToDto(investment));
    }

    [EndpointSummary("Sukuria naują investiciją į finansavimo etapą. Investicija priskiriama prisijungusiam vartotojui.")]
    [HttpPost]
    [Authorize(Roles = Roles.AdminOrInvestor)]
    [Consumes("application/json")]
    [ProducesResponseType<InvestmentDto>(StatusCodes.Status201Created, Description = "Investicija sukurta.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Vartotojo rolė neleidžia investuoti.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė arba etapas nerasti.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<InvestmentDto>> Create([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId, [Description("Naujos investicijos duomenys.")] CreateInvestmentDto dto)
    {
        if (!await RoundExists(companyId, roundId))
            return NotFound();

        var investment = new Investment
        {
            FundingRoundId = roundId,
            InvestorName = dto.InvestorName,
            Amount = dto.Amount,
            Comment = dto.Comment,
            InvestedAt = DateTime.UtcNow,
            UserId = User.GetUserId()
        };

        db.Investments.Add(investment);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { companyId, roundId, investmentId = investment.Id }, ToDto(investment));
    }

    [EndpointSummary("Atnaujina investiciją. Investuotojas gali keisti tik savo investicijas, administratorius – visas.")]
    [HttpPut("{investmentId:int}")]
    [Authorize(Roles = Roles.AdminOrInvestor)]
    [Consumes("application/json")]
    [ProducesResponseType<InvestmentDto>(StatusCodes.Status200OK, Description = "Investicija atnaujinta.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Investicija priklauso kitam vartotojui.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė, etapas arba investicija nerasti.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<InvestmentDto>> Update([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId, [Description("Investicijos Id.")] int investmentId, [Description("Nauji investicijos duomenys.")] UpdateInvestmentDto dto)
    {
        var investment = await FindInvestment(companyId, roundId, investmentId);
        if (investment is null)
            return NotFound();

        if (!CanModify(investment))
            return Forbid();

        investment.InvestorName = dto.InvestorName;
        investment.Amount = dto.Amount;
        investment.Comment = dto.Comment;

        await db.SaveChangesAsync();
        return Ok(ToDto(investment));
    }

    [EndpointSummary("Ištrina investiciją. Investuotojas gali trinti tik savo investicijas, administratorius – visas.")]
    [HttpDelete("{investmentId:int}")]
    [Authorize(Roles = Roles.AdminOrInvestor)]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Investicija ištrinta.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Investicija priklauso kitam vartotojui.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė, etapas arba investicija nerasti.")]
    public async Task<IActionResult> Delete([Description("Įmonės Id.")] int companyId, [Description("Etapo Id.")] int roundId, [Description("Investicijos Id.")] int investmentId)
    {
        var investment = await FindInvestment(companyId, roundId, investmentId);
        if (investment is null)
            return NotFound();

        if (!CanModify(investment))
            return Forbid();

        db.Investments.Remove(investment);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private bool CanModify(Investment investment) =>
        User.IsInRole(Roles.Admin) || (investment.UserId is not null && investment.UserId == User.GetUserId());

    private Task<bool> RoundExists(int companyId, int roundId) =>
        db.FundingRounds.AnyAsync(r => r.Id == roundId && r.CompanyId == companyId);

    private Task<Investment?> FindInvestment(int companyId, int roundId, int investmentId) =>
        db.Investments.FirstOrDefaultAsync(i =>
            i.Id == investmentId &&
            i.FundingRoundId == roundId &&
            i.FundingRound.CompanyId == companyId);

    private static InvestmentDto ToDto(Investment i) =>
        new(i.Id, i.FundingRoundId, i.InvestorName, i.Amount, i.Comment, i.InvestedAt, i.UserId);
}
