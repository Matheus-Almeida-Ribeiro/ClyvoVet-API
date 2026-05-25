using ClyvoVet.Data;
using ClyvoVet.DTOs;
using ClyvoVet.Models;
using ClyvoVet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Controllers;

[ApiController]
[Route("api/tutores")]
[Produces("application/json")]
public class TutoresController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TutorResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var tutores = await context.Tutores
            .Include(t => t.Pets)
            .AsNoTracking()
            .ToListAsync();

        var result = tutores.Select(t => new TutorResponseDto(
            t.Id, t.Nome, t.Email, t.Telefone, t.Pets.Count));

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TutorResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var tutor = await context.Tutores
            .Include(t => t.Pets)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (tutor is null) return NotFound(new { mensagem = $"Tutor {id} não encontrado." });

        return Ok(new TutorResponseDto(
            tutor.Id, tutor.Nome, tutor.Email, tutor.Telefone, tutor.Pets.Count));
    }

    [HttpGet("{id:int}/pets")]
    [ProducesResponseType(typeof(IEnumerable<PetResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetPetsByTutor(int id)
    {
        if (!await context.Tutores.AnyAsync(t => t.Id == id))
            return NotFound(new { mensagem = $"Tutor {id} não encontrado." });

        var pets = await context.Pets
            .Where(p => p.TutorId == id)
            .Include(p => p.Vacinas)
            .Include(p => p.Consultas)
            .Include(p => p.Medicamentos)
            .Include(p => p.Tutor)
            .AsNoTracking()
            .ToListAsync();

        return Ok(pets.Select(MapPet));
    }

    [HttpPost]
    [ProducesResponseType(typeof(TutorResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] TutorCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (await context.Tutores.AnyAsync(t => t.Email == dto.Email))
            return BadRequest(new { mensagem = "Email já cadastrado." });

        var tutor = new Tutor
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Telefone = dto.Telefone
        };

        context.Tutores.Add(tutor);
        await context.SaveChangesAsync();

        var response = new TutorResponseDto(tutor.Id, tutor.Nome, tutor.Email, tutor.Telefone, 0);
        return CreatedAtAction(nameof(GetById), new { id = tutor.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] TutorCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var tutor = await context.Tutores.FindAsync(id);
        if (tutor is null) return NotFound(new { mensagem = $"Tutor {id} não encontrado." });

        tutor.Nome = dto.Nome;
        tutor.Email = dto.Email;
        tutor.Telefone = dto.Telefone;

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var tutor = await context.Tutores.FindAsync(id);
        if (tutor is null) return NotFound(new { mensagem = $"Tutor {id} não encontrado." });

        context.Tutores.Remove(tutor);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private static PetResponseDto MapPet(Pet p)
    {
        var (score, nivel) = RiscoService.CalcularRisco(p);
        return new PetResponseDto(
            p.Id, p.Nome, p.Especie, p.Raca, p.DataNascimento,
            (int)((DateTime.Today - p.DataNascimento).TotalDays / 365.25),
            p.Peso, p.TutorId, p.Tutor?.Nome ?? string.Empty,
            score, nivel);
    }
}
