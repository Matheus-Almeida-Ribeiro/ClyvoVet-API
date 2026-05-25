using ClyvoVet.Data;
using ClyvoVet.DTOs;
using ClyvoVet.Models;
using ClyvoVet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Controllers;

[ApiController]
[Route("api/alertas")]
[Produces("application/json")]
public class AlertasController(AppDbContext context, AlertaService alertaService) : ControllerBase
{

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AlertaResponseDto>), 200)]
    public async Task<IActionResult> GetAll([FromQuery] bool? apenasNaoLidos = false)
    {
        var query = context.Alertas.Include(a => a.Pet).AsNoTracking();

        if (apenasNaoLidos == true)
            query = query.Where(a => !a.Lido);

        var alertas = await query.OrderByDescending(a => a.DataAlerta).ToListAsync();
        return Ok(alertas.Select(MapResponse));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AlertaResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var a = await context.Alertas.Include(a => a.Pet).AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
        if (a is null) return NotFound(new { mensagem = $"Alerta {id} não encontrado." });
        return Ok(MapResponse(a));
    }

    [HttpPost("gerar-global")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> GerarGlobal()
    {
        await alertaService.GerarAlertasGlobalAsync();
        var total = await context.Alertas.CountAsync(a => !a.Lido);
        return Ok(new { mensagem = "Varredura de alertas concluída.", alertasNaoLidos = total });
    }

    [HttpPatch("{id:int}/marcar-lido")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> MarcarLido(int id)
    {
        var alerta = await context.Alertas.FindAsync(id);
        if (alerta is null) return NotFound(new { mensagem = $"Alerta {id} não encontrado." });

        alerta.Lido = true;
        await context.SaveChangesAsync();
        return NoContent();
    }


    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var alerta = await context.Alertas.FindAsync(id);
        if (alerta is null) return NotFound(new { mensagem = $"Alerta {id} não encontrado." });

        context.Alertas.Remove(alerta);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static AlertaResponseDto MapResponse(Alerta a) => new(
        a.Id, a.Tipo.ToString(), a.Mensagem, a.DataAlerta,
        a.Lido, a.PetId, a.Pet?.Nome ?? string.Empty);
}
