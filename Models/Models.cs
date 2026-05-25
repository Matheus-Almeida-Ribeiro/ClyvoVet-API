namespace ClyvoVet.Models;

public enum StatusConsulta
{
    Agendada,
    Realizada,
    Cancelada
}

public enum TipoAlerta
{
    VacinaProxima,
    MedicamentoVencendo,
    AusenciaRetorno
}

public class Tutor
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    public ICollection<Pet> Pets { get; set; } = [];
}

public class Pet
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string Raca { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public decimal Peso { get; set; }

    public int TutorId { get; set; }
    public Tutor Tutor { get; set; } = null!;

    public ICollection<Consulta> Consultas { get; set; } = [];
    public ICollection<Vacina> Vacinas { get; set; } = [];
    public ICollection<Medicamento> Medicamentos { get; set; } = [];
    public ICollection<Alerta> Alertas { get; set; } = [];
}

public class Clinica
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;

    public ICollection<Consulta> Consultas { get; set; } = [];
}

public class Consulta
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
    public int ClinicaId { get; set; }
    public Clinica Clinica { get; set; } = null!;
    public DateTime DataConsulta { get; set; }
    public string Observacoes { get; set; } = string.Empty;
    public StatusConsulta Status { get; set; } = StatusConsulta.Agendada;
}

public class Vacina
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataAplicacao { get; set; }
    public DateTime ProximaDose { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
}

public class Medicamento
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Dosagem { get; set; } = string.Empty;
    public string Frequencia { get; set; } = string.Empty;
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
}

public class Alerta
{
    public int Id { get; set; }
    public TipoAlerta Tipo { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public DateTime DataAlerta { get; set; }
    public bool Lido { get; set; } = false;
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;
}
