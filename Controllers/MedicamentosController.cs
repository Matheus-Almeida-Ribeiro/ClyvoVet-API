using ClyvoVet.Data;
using ClyvoVet.DTOs;
using ClyvoVet.Models;
using ClyvoVet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Controllers;

[ApiController]
[Route("api/medicamentos")]
[Produces("application/json")]
public class MedicamentosController(AppDbContext context, AlertaService alertaService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MedicamentoResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var meds = await context.Medicamentos.Include(m => m.Pet).AsNoTracking().ToListAsync();
        return Ok(meds.Select(MapResponse));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MedicamentoResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var m = await context.Medicamentos.Include(m => m.Pet).AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (m is null) return NotFound(new { mensagem = $"Medicamento {id} não encontrado." });
        return Ok(MapResponse(m));
    }

    [HttpPost]
    [ProducesResponseType(typeof(MedicamentoResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] MedicamentoCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await context.Pets.AnyAsync(p => p.Id == dto.PetId))
            return BadRequest(new { mensagem = $"Pet {dto.PetId} não encontrado." });

        if (dto.DataFim <= dto.DataInicio)
            return BadRequest(new { mensagem = "Data de fim deve ser posterior à data de início." });

        var med = new Medicamento
        {
            Nome = dto.Nome,
            Dosagem = dto.Dosagem,
            Frequencia = dto.Frequencia,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim,
            PetId = dto.PetId
        };

        context.Medicamentos.Add(med);
        await context.SaveChangesAsync();
        await alertaService.GerarAlertasParaPetAsync(dto.PetId);

        var completo = await context.Medicamentos.Include(m => m.Pet).FirstAsync(m => m.Id == med.Id);
        return CreatedAtAction(nameof(GetById), new { id = med.Id }, MapResponse(completo));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] MedicamentoCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var med = await context.Medicamentos.FindAsync(id);
        if (med is null) return NotFound(new { mensagem = $"Medicamento {id} não encontrado." });

        med.Nome = dto.Nome;
        med.Dosagem = dto.Dosagem;
        med.Frequencia = dto.Frequencia;
        med.DataInicio = dto.DataInicio;
        med.DataFim = dto.DataFim;

        await context.SaveChangesAsync();
        await alertaService.GerarAlertasParaPetAsync(med.PetId);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var med = await context.Medicamentos.FindAsync(id);
        if (med is null) return NotFound(new { mensagem = $"Medicamento {id} não encontrado." });

        context.Medicamentos.Remove(med);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static MedicamentoResponseDto MapResponse(Medicamento m) => new(
        m.Id, m.Nome, m.Dosagem, m.Frequencia,
        m.DataInicio, m.DataFim, m.DataFim >= DateTime.Today,
        m.PetId, m.Pet?.Nome ?? string.Empty);
}
