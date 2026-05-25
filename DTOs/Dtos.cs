using System.ComponentModel.DataAnnotations;
using ClyvoVet.Models;

namespace ClyvoVet.DTOs;
public class TutorCreateDto
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Telefone { get; set; } = string.Empty;
}

public record TutorResponseDto(
    int Id,
    string Nome,
    string Email,
    string Telefone,
    int TotalPets
);



public class PetCreateDto
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [MaxLength(200)]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Espécie é obrigatória")]
    [MaxLength(100)]
    public string Especie { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Raca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de nascimento é obrigatória")]
    public DateTime DataNascimento { get; set; }

    [Range(0.1, 500, ErrorMessage = "Peso deve ser entre 0.1 e 500 kg")]
    public decimal Peso { get; set; }

    [Required(ErrorMessage = "TutorId é obrigatório")]
    public int TutorId { get; set; }
}

public record PetResponseDto(
    int Id,
    string Nome,
    string Especie,
    string Raca,
    DateTime DataNascimento,
    int IdadeEmAnos,
    decimal Peso,
    int TutorId,
    string NomeTutor,
    int ScoreRisco,
    string NivelRisco
);
public class ConsultaCreateDto
{
    [Required] public int PetId { get; set; }
    [Required] public int ClinicaId { get; set; }
    [Required] public DateTime DataConsulta { get; set; }
    [MaxLength(2000)] public string Observacoes { get; set; } = string.Empty;
    public StatusConsulta Status { get; set; } = StatusConsulta.Agendada;
}

public record ConsultaResponseDto(
    int Id,
    int PetId,
    string NomePet,
    int ClinicaId,
    string NomeClinica,
    DateTime DataConsulta,
    string Observacoes,
    string Status
);

public class ClinicaCreateDto
{
    [Required][MaxLength(200)] public string Nome { get; set; } = string.Empty;
    [MaxLength(400)] public string Endereco { get; set; } = string.Empty;
    [MaxLength(30)] public string Telefone { get; set; } = string.Empty;
}

public record ClinicaResponseDto(
    int Id,
    string Nome,
    string Endereco,
    string Telefone
);


public class VacinaCreateDto
{
    [Required][MaxLength(200)] public string Nome { get; set; } = string.Empty;
    [Required] public DateTime DataAplicacao { get; set; }
    [Required] public DateTime ProximaDose { get; set; }
    [Required] public int PetId { get; set; }
}

public record VacinaResponseDto(
    int Id,
    string Nome,
    DateTime DataAplicacao,
    DateTime ProximaDose,
    bool VencidaOuProxima,
    int DiasParaProximaDose,
    int PetId,
    string NomePet
);

public class MedicamentoCreateDto
{
    [Required][MaxLength(200)] public string Nome { get; set; } = string.Empty;
    [MaxLength(200)] public string Dosagem { get; set; } = string.Empty;
    [MaxLength(200)] public string Frequencia { get; set; } = string.Empty;
    [Required] public DateTime DataInicio { get; set; }
    [Required] public DateTime DataFim { get; set; }
    [Required] public int PetId { get; set; }
}

public record MedicamentoResponseDto(
    int Id,
    string Nome,
    string Dosagem,
    string Frequencia,
    DateTime DataInicio,
    DateTime DataFim,
    bool Ativo,
    int PetId,
    string NomePet
);

public record AlertaResponseDto(
    int Id,
    string Tipo,
    string Mensagem,
    DateTime DataAlerta,
    bool Lido,
    int PetId,
    string NomePet
);
