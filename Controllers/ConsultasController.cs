using ClyvoVet.Data;
using ClyvoVet.DTOs;
using ClyvoVet.Models;
using ClyvoVet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Controllers;

[ApiController]
[Route("api/consultas")]
[Produces("application/json")]
public class ConsultasController(AppDbContext context, AlertaService alertaService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ConsultaResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var consultas = await context.Consultas
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .AsNoTracking()
            .OrderByDescending(c => c.DataConsulta)
            .ToListAsync();

        return Ok(consultas.Select(MapResponse));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ConsultaResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await context.Consultas
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (c is null) return NotFound(new { mensagem = $"Consulta {id} não encontrada." });
        return Ok(MapResponse(c));
    }
    [HttpPost]
    [ProducesResponseType(typeof(ConsultaResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] ConsultaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await context.Pets.AnyAsync(p => p.Id == dto.PetId))
            return BadRequest(new { mensagem = $"Pet {dto.PetId} não encontrado." });

        if (!await context.Clinicas.AnyAsync(cl => cl.Id == dto.ClinicaId))
            return BadRequest(new { mensagem = $"Clínica {dto.ClinicaId} não encontrada." });

        var consulta = new Consulta
        {
            PetId = dto.PetId,
            ClinicaId = dto.ClinicaId,
            DataConsulta = dto.DataConsulta,
            Observacoes = dto.Observacoes,
            Status = dto.Status
        };

        context.Consultas.Add(consulta);
        await context.SaveChangesAsync();
        await alertaService.GerarAlertasParaPetAsync(dto.PetId);

        var completa = await context.Consultas
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .FirstAsync(c => c.Id == consulta.Id);

        return CreatedAtAction(nameof(GetById), new { id = consulta.Id }, MapResponse(completa));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] ConsultaCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var consulta = await context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound(new { mensagem = $"Consulta {id} não encontrada." });

        consulta.DataConsulta = dto.DataConsulta;
        consulta.Observacoes = dto.Observacoes;
        consulta.Status = dto.Status;
        consulta.ClinicaId = dto.ClinicaId;

        await context.SaveChangesAsync();
        await alertaService.GerarAlertasParaPetAsync(consulta.PetId);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var consulta = await context.Consultas.FindAsync(id);
        if (consulta is null) return NotFound(new { mensagem = $"Consulta {id} não encontrada." });

        context.Consultas.Remove(consulta);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static ConsultaResponseDto MapResponse(Consulta c) => new(
        c.Id, c.PetId, c.Pet?.Nome ?? string.Empty,
        c.ClinicaId, c.Clinica?.Nome ?? string.Empty,
        c.DataConsulta, c.Observacoes, c.Status.ToString());
}
