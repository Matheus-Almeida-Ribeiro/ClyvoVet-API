using ClyvoVet.Data;
using ClyvoVet.DTOs;
using ClyvoVet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Controllers;

[ApiController]
[Route("api/clinicas")]
[Produces("application/json")]
public class ClinicasController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClinicaResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var clinicas = await context.Clinicas.AsNoTracking().ToListAsync();
        return Ok(clinicas.Select(MapResponse));
    }


    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClinicaResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await context.Clinicas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (c is null) return NotFound(new { mensagem = $"Clínica {id} não encontrada." });
        return Ok(MapResponse(c));
    }


    [HttpPost]
    [ProducesResponseType(typeof(ClinicaResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] ClinicaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var clinica = new Clinica { Nome = dto.Nome, Endereco = dto.Endereco, Telefone = dto.Telefone };
        context.Clinicas.Add(clinica);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = clinica.Id }, MapResponse(clinica));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] ClinicaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var clinica = await context.Clinicas.FindAsync(id);
        if (clinica is null) return NotFound(new { mensagem = $"Clínica {id} não encontrada." });

        clinica.Nome = dto.Nome;
        clinica.Endereco = dto.Endereco;
        clinica.Telefone = dto.Telefone;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var clinica = await context.Clinicas.FindAsync(id);
        if (clinica is null) return NotFound(new { mensagem = $"Clínica {id} não encontrada." });

        context.Clinicas.Remove(clinica);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static ClinicaResponseDto MapResponse(Clinica c) =>
        new(c.Id, c.Nome, c.Endereco, c.Telefone);
}
