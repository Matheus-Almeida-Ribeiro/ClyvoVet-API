using ClyvoVet.Data;
using ClyvoVet.DTOs;
using ClyvoVet.Models;
using ClyvoVet.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Controllers;

[ApiController]
[Route("api/pets")]
[Produces("application/json")]
public class PetsController(AppDbContext context, AlertaService alertaService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PetResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var pets = await context.Pets
            .Include(p => p.Tutor)
            .Include(p => p.Vacinas)
            .Include(p => p.Consultas)
            .Include(p => p.Medicamentos)
            .AsNoTracking()
            .ToListAsync();

        return Ok(pets.Select(MapPet));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PetResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var pet = await CarregarPetCompleto(id);
        if (pet is null) return NotFound(new { mensagem = $"Pet {id} não encontrado." });
        return Ok(MapPet(pet));
    }

    [HttpGet("{id:int}/vacinas")]
    [ProducesResponseType(typeof(IEnumerable<VacinaResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetVacinas(int id)
    {
        if (!await PetExiste(id)) return NotFound(new { mensagem = $"Pet {id} não encontrado." });

        var vacinas = await context.Vacinas
            .Where(v => v.PetId == id)
            .Include(v => v.Pet)
            .AsNoTracking()
            .ToListAsync();

        return Ok(vacinas.Select(MapVacina));
    }

    [HttpGet("{id:int}/consultas")]
    [ProducesResponseType(typeof(IEnumerable<ConsultaResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetConsultas(int id)
    {
        if (!await PetExiste(id)) return NotFound(new { mensagem = $"Pet {id} não encontrado." });

        var consultas = await context.Consultas
            .Where(c => c.PetId == id)
            .Include(c => c.Pet)
            .Include(c => c.Clinica)
            .AsNoTracking()
            .OrderByDescending(c => c.DataConsulta)
            .ToListAsync();

        return Ok(consultas.Select(MapConsulta));
    }

    [HttpGet("{id:int}/medicamentos")]
    [ProducesResponseType(typeof(IEnumerable<MedicamentoResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetMedicamentos(int id)
    {
        if (!await PetExiste(id)) return NotFound(new { mensagem = $"Pet {id} não encontrado." });

        var meds = await context.Medicamentos
            .Where(m => m.PetId == id)
            .Include(m => m.Pet)
            .AsNoTracking()
            .ToListAsync();

        return Ok(meds.Select(MapMedicamento));
    }

    [HttpGet("{id:int}/alertas")]
    [ProducesResponseType(typeof(IEnumerable<AlertaResponseDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetAlertas(int id)
    {
        if (!await PetExiste(id)) return NotFound(new { mensagem = $"Pet {id} não encontrado." });

        await alertaService.GerarAlertasParaPetAsync(id);

        var alertas = await context.Alertas
            .Where(a => a.PetId == id)
            .Include(a => a.Pet)
            .AsNoTracking()
            .OrderByDescending(a => a.DataAlerta)
            .ToListAsync();

        return Ok(alertas.Select(MapAlerta));
    }

    [HttpGet("{id:int}/score-risco")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetScoreRisco(int id)
    {
        var pet = await context.Pets
            .Include(p => p.Vacinas)
            .Include(p => p.Consultas)
            .Include(p => p.Medicamentos)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pet is null) return NotFound(new { mensagem = $"Pet {id} não encontrado." });

        var (score, nivel) = RiscoService.CalcularRisco(pet);

        return Ok(new
        {
            PetId = id,
            NomePet = pet.Nome,
            ScoreRisco = score,
            NivelRisco = nivel,
            Detalhes = new
            {
                Idade = (int)((DateTime.Today - pet.DataNascimento).TotalDays / 365.25),
                VacinasAtrasadas = pet.Vacinas?.Count(v => v.ProximaDose < DateTime.Today) ?? 0,
                MedicamentosAtivos = pet.Medicamentos?.Count(m => m.DataFim >= DateTime.Today) ?? 0,
                DiasUltimaConsulta = pet.Consultas?
                    .Where(c => c.Status == StatusConsulta.Realizada)
                    .OrderByDescending(c => c.DataConsulta)
                    .Select(c => (int)(DateTime.Today - c.DataConsulta).TotalDays)
                    .FirstOrDefault()
            }
        });
    }

    [HttpPost]
    [ProducesResponseType(typeof(PetResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] PetCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (!await context.Tutores.AnyAsync(t => t.Id == dto.TutorId))
            return BadRequest(new { mensagem = $"Tutor {dto.TutorId} não encontrado." });

        var pet = new Pet
        {
            Nome = dto.Nome,
            Especie = dto.Especie,
            Raca = dto.Raca,
            DataNascimento = dto.DataNascimento,
            Peso = dto.Peso,
            TutorId = dto.TutorId
        };

        context.Pets.Add(pet);
        await context.SaveChangesAsync();

        var petCompleto = await CarregarPetCompleto(pet.Id);
        return CreatedAtAction(nameof(GetById), new { id = pet.Id }, MapPet(petCompleto!));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(int id, [FromBody] PetCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var pet = await context.Pets.FindAsync(id);
        if (pet is null) return NotFound(new { mensagem = $"Pet {id} não encontrado." });

        if (!await context.Tutores.AnyAsync(t => t.Id == dto.TutorId))
            return BadRequest(new { mensagem = $"Tutor {dto.TutorId} não encontrado." });

        pet.Nome = dto.Nome;
        pet.Especie = dto.Especie;
        pet.Raca = dto.Raca;
        pet.DataNascimento = dto.DataNascimento;
        pet.Peso = dto.Peso;
        pet.TutorId = dto.TutorId;

        await context.SaveChangesAsync();
        await alertaService.GerarAlertasParaPetAsync(id);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await context.Pets.FindAsync(id);
        if (pet is null) return NotFound(new { mensagem = $"Pet {id} não encontrado." });

        context.Pets.Remove(pet);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private Task<bool> PetExiste(int id) =>
        context.Pets.AnyAsync(p => p.Id == id);

    private Task<Pet?> CarregarPetCompleto(int id) =>
        context.Pets
            .Include(p => p.Tutor)
            .Include(p => p.Vacinas)
            .Include(p => p.Consultas)
            .Include(p => p.Medicamentos)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

    private static PetResponseDto MapPet(Pet p)
    {
        var (score, nivel) = RiscoService.CalcularRisco(p);
        return new PetResponseDto(
            p.Id, p.Nome, p.Especie, p.Raca, p.DataNascimento,
            (int)((DateTime.Today - p.DataNascimento).TotalDays / 365.25),
            p.Peso, p.TutorId, p.Tutor?.Nome ?? string.Empty,
            score, nivel);
    }

    private static VacinaResponseDto MapVacina(Vacina v) => new(
        v.Id, v.Nome, v.DataAplicacao, v.ProximaDose,
        v.ProximaDose <= DateTime.Today.AddDays(30),
        (int)(v.ProximaDose - DateTime.Today).TotalDays,
        v.PetId, v.Pet?.Nome ?? string.Empty);

    private static ConsultaResponseDto MapConsulta(Consulta c) => new(
        c.Id, c.PetId, c.Pet?.Nome ?? string.Empty,
        c.ClinicaId, c.Clinica?.Nome ?? string.Empty,
        c.DataConsulta, c.Observacoes, c.Status.ToString());

    private static MedicamentoResponseDto MapMedicamento(Medicamento m) => new(
        m.Id, m.Nome, m.Dosagem, m.Frequencia,
        m.DataInicio, m.DataFim, m.DataFim >= DateTime.Today,
        m.PetId, m.Pet?.Nome ?? string.Empty);

    private static AlertaResponseDto MapAlerta(Alerta a) => new(
        a.Id, a.Tipo.ToString(), a.Mensagem, a.DataAlerta,
        a.Lido, a.PetId, a.Pet?.Nome ?? string.Empty);
}
