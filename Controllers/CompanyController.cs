using System.ComponentModel;
using Investavimas.Api.Data;
using Investavimas.Api.Dtos;
using Investavimas.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Controllers;

[ApiController]
[Route("api/companies")]
[Produces("application/json")]
[Tags("Companies")]
public class CompanyController(AppDbContext db) : ControllerBase
{
    [EndpointSummary("Grąžina visų įmonių sąrašą.")]
    [HttpGet]
    [ProducesResponseType<IEnumerable<CompanyDto>>(StatusCodes.Status200OK, Description = "Įmonių sąrašas.")]
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetAll()
    {
        var companies = await db.Companies
            .OrderBy(c => c.Id)
            .Select(c => ToDto(c))
            .ToListAsync();

        return Ok(companies);
    }

    [EndpointSummary("Grąžina vieną įmonę pagal Id.")]
    [HttpGet("{companyId:int}")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK, Description = "Rasta įmonė.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė nerasta.")]
    public async Task<ActionResult<CompanyDto>> Get([Description("Įmonės Id.")] int companyId)
    {
        var company = await db.Companies.FindAsync(companyId);
        if (company is null)
            return NotFound();

        return Ok(ToDto(company));
    }

    [EndpointSummary("Sukuria naują įmonę.")]
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Veiksmas leidžiamas tik administratoriui.")]
    [Consumes("application/json")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status201Created, Description = "Įmonė sukurta. Location antraštėje – naujos įmonės adresas.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<CompanyDto>> Create([Description("Naujos įmonės duomenys.")] CreateCompanyDto dto)
    {
        var company = new Company
        {
            Name = dto.Name,
            Description = dto.Description,
            Industry = dto.Industry,
            FoundedYear = dto.FoundedYear,
            CreatedAt = DateTime.UtcNow
        };

        db.Companies.Add(company);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { companyId = company.Id }, ToDto(company));
    }

    [EndpointSummary("Atnaujina esamą įmonę.")]
    [HttpPut("{companyId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Veiksmas leidžiamas tik administratoriui.")]
    [Consumes("application/json")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK, Description = "Įmonė atnaujinta.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, Description = "Neteisingas JSON formatas.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė nerasta.")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, Description = "Duomenys nepraėjo validacijos.")]
    public async Task<ActionResult<CompanyDto>> Update([Description("Įmonės Id.")] int companyId, [Description("Nauji įmonės duomenys.")] UpdateCompanyDto dto)
    {
        var company = await db.Companies.FindAsync(companyId);
        if (company is null)
            return NotFound();

        company.Name = dto.Name;
        company.Description = dto.Description;
        company.Industry = dto.Industry;
        company.FoundedYear = dto.FoundedYear;

        await db.SaveChangesAsync();

        return Ok(ToDto(company));
    }

    [EndpointSummary("Ištrina įmonę kartu su jos etapais ir investicijomis.")]
    [HttpDelete("{companyId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "Žetonas nepateiktas arba negalioja.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, Description = "Veiksmas leidžiamas tik administratoriui.")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Įmonė ištrinta.")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Įmonė nerasta.")]
    public async Task<IActionResult> Delete([Description("Įmonės Id.")] int companyId)
    {
        var company = await db.Companies.FindAsync(companyId);
        if (company is null)
            return NotFound();

        db.Companies.Remove(company);
        await db.SaveChangesAsync();

        return NoContent();
    }

    private static CompanyDto ToDto(Company c) =>
        new(c.Id, c.Name, c.Description, c.Industry, c.FoundedYear, c.CreatedAt);
}
