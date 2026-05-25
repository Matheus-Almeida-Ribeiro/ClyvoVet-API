using ClyvoVet.Models;

namespace ClyvoVet.Services;
public static class RiscoService
{
    public static (int Score, string Nivel) CalcularRisco(Pet pet)
    {
        int score = 0;
        var hoje = DateTime.Today;
        var idadeAnos = (hoje - pet.DataNascimento).TotalDays / 365.25;
        score += idadeAnos switch
        {
            > 10 => 25,
            > 7 => 15,
            > 5 => 5,
            _ => 0
        };
        var vacinasAtrasadas = pet.Vacinas?.Count(v => v.ProximaDose < hoje) ?? 0;
        score += vacinasAtrasadas * 15;
        var ultimaConsulta = pet.Consultas?
            .Where(c => c.Status == StatusConsulta.Realizada)
            .OrderByDescending(c => c.DataConsulta)
            .FirstOrDefault();

        if (ultimaConsulta is null)
        {
            score += 30;
        }
        else
        {
            var diasSemConsulta = (hoje - ultimaConsulta.DataConsulta).TotalDays;
            score += diasSemConsulta switch
            {
                > 365 => 30,
                > 180 => 20,
                > 90 => 10,
                _ => 0
            };
        }
        var medicamentosAtivos = pet.Medicamentos?.Count(m => m.DataFim >= hoje) ?? 0;
        score += medicamentosAtivos switch
        {
            >= 3 => 15,
            >= 1 => 8,
            _ => 0
        };

        var especie = pet.Especie?.ToLowerInvariant();
        if (especie == "cão" && pet.Peso > 35) score += 10;
        if (especie == "gato" && pet.Peso > 6) score += 10;

        score = Math.Clamp(score, 0, 100);

        var nivel = score switch
        {
            <= 20 => "Baixo",
            <= 40 => "Moderado",
            <= 65 => "Alto",
            _ => "Crítico"
        };

        return (score, nivel);
    }
}
