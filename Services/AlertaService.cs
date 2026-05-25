using ClyvoVet.Data;
using ClyvoVet.Models;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Services;
public class AlertaService(AppDbContext context)
{
    public async Task GerarAlertasParaPetAsync(int petId)
    {
        var pet = await context.Pets
            .Include(p => p.Vacinas)
            .Include(p => p.Medicamentos)
            .Include(p => p.Consultas)
            .FirstOrDefaultAsync(p => p.Id == petId);

        if (pet is null) return;

        var hoje = DateTime.Today;
        var alertasNovos = new List<Alerta>();
        foreach (var vacina in pet.Vacinas)
        {
            var diasRestantes = (vacina.ProximaDose - hoje).TotalDays;
            if (diasRestantes is <= 30 and >= 0)
            {
                var jaExiste = await context.Alertas.AnyAsync(a =>
                    a.PetId == petId &&
                    a.Tipo == TipoAlerta.VacinaProxima &&
                    a.Mensagem.Contains(vacina.Nome) &&
                    a.DataAlerta >= hoje.AddDays(-1));

                if (!jaExiste)
                    alertasNovos.Add(new Alerta
                    {
                        PetId = petId,
                        Tipo = TipoAlerta.VacinaProxima,
                        Mensagem = $"Vacina '{vacina.Nome}' deve ser aplicada em {(int)diasRestantes} dia(s). Próxima dose: {vacina.ProximaDose:dd/MM/yyyy}.",
                        DataAlerta = hoje
                    });
            }
        }
        foreach (var med in pet.Medicamentos.Where(m => m.DataFim >= hoje))
        {
            var diasRestantes = (med.DataFim - hoje).TotalDays;
            if (diasRestantes <= 7)
            {
                var jaExiste = await context.Alertas.AnyAsync(a =>
                    a.PetId == petId &&
                    a.Tipo == TipoAlerta.MedicamentoVencendo &&
                    a.Mensagem.Contains(med.Nome) &&
                    a.DataAlerta >= hoje.AddDays(-1));

                if (!jaExiste)
                    alertasNovos.Add(new Alerta
                    {
                        PetId = petId,
                        Tipo = TipoAlerta.MedicamentoVencendo,
                        Mensagem = $"Medicamento '{med.Nome}' ({med.Dosagem}) termina em {(int)diasRestantes} dia(s). Verificar renovação.",
                        DataAlerta = hoje
                    });
            }
        }
        var ultimaConsulta = pet.Consultas
            .Where(c => c.Status == StatusConsulta.Realizada)
            .OrderByDescending(c => c.DataConsulta)
            .FirstOrDefault();

        if (ultimaConsulta is not null)
        {
            var diasSemConsulta = (hoje - ultimaConsulta.DataConsulta).TotalDays;
            if (diasSemConsulta > 180)
            {
                var jaExiste = await context.Alertas.AnyAsync(a =>
                    a.PetId == petId &&
                    a.Tipo == TipoAlerta.AusenciaRetorno &&
                    a.DataAlerta >= hoje.AddDays(-30));

                if (!jaExiste)
                    alertasNovos.Add(new Alerta
                    {
                        PetId = petId,
                        Tipo = TipoAlerta.AusenciaRetorno,
                        Mensagem = $"Há {(int)diasSemConsulta} dias sem consulta realizada. Agende um check-up preventivo.",
                        DataAlerta = hoje
                    });
            }
        }

        if (alertasNovos.Count > 0)
        {
            context.Alertas.AddRange(alertasNovos);
            await context.SaveChangesAsync();
        }
    }
    public async Task GerarAlertasGlobalAsync()
    {
        var petIds = await context.Pets.Select(p => p.Id).ToListAsync();
        foreach (var id in petIds)
            await GerarAlertasParaPetAsync(id);
    }
}
