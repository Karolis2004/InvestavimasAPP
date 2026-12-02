using Investavimas.Api.Data;
using Investavimas.Api.Dtos;
using Investavimas.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Controllers;

[ApiController]
[Route("api/companies")]
[Produces("application/json")]
[Tags("Companies")]
public class CompanyController(AppDbContext db) : ControllerBase
{
    /// <summary>Grąžina visų įmonių sąrašą.</summary>
    /// <response code="200">Įmonių sąrašas.</response>
    [HttpGet]
    [ProducesResponseType<IEnumerable<CompanyDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CompanyDto>>> GetAll()
    {
        var companies = await db.Companies
            .OrderBy(c => c.Id)
            .Select(c => ToDto(c))
            .ToListAsync();

        return Ok(companies);
    }

    /// <summary>Grąžina vieną įmonę pagal Id.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <response code="200">Rasta įmonė.</response>
    /// <response code="404">Įmonė nerasta.</response>
    [HttpGet("{companyId:int}")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyDto>> Get(int companyId)
    {
        var company = await db.Companies.FindAsync(companyId);
        if (company is null)
            return NotFound();

        return Ok(ToDto(company));
    }

    /// <summary>Sukuria naują įmonę.</summary>
    /// <param name="dto">Naujos įmonės duomenys.</param>
    /// <response code="201">Įmonė sukurta. Location antraštėje – naujos įmonės adresas.</response>
    /// <response code="400">Neteisingas JSON formatas.</response>
    /// <response code="422">Duomenys nepraėjo validacijos.</response>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CompanyDto>> Create(CreateCompanyDto dto)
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

    /// <summary>Atnaujina esamą įmonę.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <param name="dto">Nauji įmonės duomenys.</param>
    /// <response code="200">Įmonė atnaujinta.</response>
    /// <response code="400">Neteisingas JSON formatas.</response>
    /// <response code="404">Įmonė nerasta.</response>
    /// <response code="422">Duomenys nepraėjo validacijos.</response>
    [HttpPut("{companyId:int}")]
    [Consumes("application/json")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CompanyDto>> Update(int companyId, UpdateCompanyDto dto)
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

    /// <summary>Ištrina įmonę kartu su jos etapais ir investicijomis.</summary>
    /// <param name="companyId">Įmonės Id.</param>
    /// <response code="204">Įmonė ištrinta.</response>
    /// <response code="404">Įmonė nerasta.</response>
    [HttpDelete("{companyId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int companyId)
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
