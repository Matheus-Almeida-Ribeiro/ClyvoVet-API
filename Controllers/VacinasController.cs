using ClyvoVet.Data;
using ClyvoVet.DTOs;
using ClyvoVet.Models;
using ClyvoVet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Controllers;

[ApiController]
[Route("api/vacinas")]
[Produces("application/json")]
public class VacinasController(AppDbContext context, AlertaService alertaService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VacinaResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var vacinas = await context.Vacinas.Include(v => v.Pet).AsNoTracking().ToListAsync();
        return Ok(vacinas.Select(MapResponse));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(VacinaResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var v = await context.Vacinas.Include(v => v.Pet).AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);
        if (v is null) return NotFound(new { mensagem = $"Vacina {id} não encontrada." });
        return Ok(MapResponse(v));
    }

    [HttpPost]
    [ProducesResponseType(typeof(VacinaResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] VacinaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await context.Pets.AnyAsync(p => p.Id == dto.PetId))
            return BadRequest(new { mensagem = $"Pet {dto.PetId} não encontrado." });

        if (dto.ProximaDose <= dto.DataAplicacao)
            return BadRequest(new { mensagem = "Próxima dose deve ser posterior à data de aplicação." });

        var vacina = new Vacina
        {
            Nome = dto.Nome,
            DataAplicacao = dto.DataAplicacao,
            ProximaDose = dto.ProximaDose,
            PetId = dto.PetId
        };

        context.Vacinas.Add(vacina);
        await context.SaveChangesAsync();
        await alertaService.GerarAlertasParaPetAsync(dto.PetId);

        var completa = await context.Vacinas.Include(v => v.Pet).FirstAsync(v => v.Id == vacina.Id);
        return CreatedAtAction(nameof(GetById), new { id = vacina.Id }, MapResponse(completa));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] VacinaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var vacina = await context.Vacinas.FindAsync(id);
        if (vacina is null) return NotFound(new { mensagem = $"Vacina {id} não encontrada." });

        vacina.Nome = dto.Nome;
        vacina.DataAplicacao = dto.DataAplicacao;
        vacina.ProximaDose = dto.ProximaDose;

        await context.SaveChangesAsync();
        await alertaService.GerarAlertasParaPetAsync(vacina.PetId);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var vacina = await context.Vacinas.FindAsync(id);
        if (vacina is null) return NotFound(new { mensagem = $"Vacina {id} não encontrada." });

        context.Vacinas.Remove(vacina);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static VacinaResponseDto MapResponse(Vacina v) => new(
        v.Id, v.Nome, v.DataAplicacao, v.ProximaDose,
        v.ProximaDose <= DateTime.Today.AddDays(30),
        (int)(v.ProximaDose - DateTime.Today).TotalDays,
        v.PetId, v.Pet?.Nome ?? string.Empty);
}
