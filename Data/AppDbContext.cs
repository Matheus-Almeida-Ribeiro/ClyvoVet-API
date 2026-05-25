using ClyvoVet.Models;
using Microsoft.EntityFrameworkCore;

namespace ClyvoVet.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Tutor> Tutores => Set<Tutor>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Clinica> Clinicas => Set<Clinica>();
    public DbSet<Consulta> Consultas => Set<Consulta>();
    public DbSet<Vacina> Vacinas => Set<Vacina>();
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
    public DbSet<Alerta> Alertas => Set<Alerta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tutor>(e =>
        {
            e.ToTable("TUTORES");
            e.HasKey(t => t.Id);
            e.Property(t => t.Id).HasColumnName("ID").UseIdentityColumn();
            e.Property(t => t.Nome).HasColumnName("NOME").HasMaxLength(200).IsRequired();
            e.Property(t => t.Email).HasColumnName("EMAIL").HasMaxLength(200).IsRequired();
            e.Property(t => t.Telefone).HasColumnName("TELEFONE").HasMaxLength(30);
        });

        modelBuilder.Entity<Pet>(e =>
        {
            e.ToTable("PETS");
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).HasColumnName("ID").UseIdentityColumn();
            e.Property(p => p.Nome).HasColumnName("NOME").HasMaxLength(200).IsRequired();
            e.Property(p => p.Especie).HasColumnName("ESPECIE").HasMaxLength(100).IsRequired();
            e.Property(p => p.Raca).HasColumnName("RACA").HasMaxLength(100);
            e.Property(p => p.DataNascimento).HasColumnName("DATA_NASCIMENTO").IsRequired();
            e.Property(p => p.Peso).HasColumnName("PESO").HasColumnType("NUMBER(8,3)");
            e.Property(p => p.TutorId).HasColumnName("TUTOR_ID");

            e.HasOne(p => p.Tutor)
             .WithMany(t => t.Pets)
             .HasForeignKey(p => p.TutorId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Clinica>(e =>
        {
            e.ToTable("CLINICAS");
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).HasColumnName("ID").UseIdentityColumn();
            e.Property(c => c.Nome).HasColumnName("NOME").HasMaxLength(200).IsRequired();
            e.Property(c => c.Endereco).HasColumnName("ENDERECO").HasMaxLength(400);
            e.Property(c => c.Telefone).HasColumnName("TELEFONE").HasMaxLength(30);
        });

        modelBuilder.Entity<Consulta>(e =>
        {
            e.ToTable("CONSULTAS");
            e.HasKey(c => c.Id);
            e.Property(c => c.Id).HasColumnName("ID").UseIdentityColumn();
            e.Property(c => c.PetId).HasColumnName("PET_ID");
            e.Property(c => c.ClinicaId).HasColumnName("CLINICA_ID");
            e.Property(c => c.DataConsulta).HasColumnName("DATA_CONSULTA").IsRequired();
            e.Property(c => c.Observacoes).HasColumnName("OBSERVACOES").HasMaxLength(2000);
            e.Property(c => c.Status).HasColumnName("STATUS").HasConversion<string>().HasMaxLength(30);

            e.HasOne(c => c.Pet)
             .WithMany(p => p.Consultas)
             .HasForeignKey(c => c.PetId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(c => c.Clinica)
             .WithMany(cl => cl.Consultas)
             .HasForeignKey(c => c.ClinicaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Vacina>(e =>
        {
            e.ToTable("VACINAS");
            e.HasKey(v => v.Id);
            e.Property(v => v.Id).HasColumnName("ID").UseIdentityColumn();
            e.Property(v => v.Nome).HasColumnName("NOME").HasMaxLength(200).IsRequired();
            e.Property(v => v.DataAplicacao).HasColumnName("DATA_APLICACAO").IsRequired();
            e.Property(v => v.ProximaDose).HasColumnName("PROXIMA_DOSE");
            e.Property(v => v.PetId).HasColumnName("PET_ID");

            e.HasOne(v => v.Pet)
             .WithMany(p => p.Vacinas)
             .HasForeignKey(v => v.PetId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Medicamento>(e =>
        {
            e.ToTable("MEDICAMENTOS");
            e.HasKey(m => m.Id);
            e.Property(m => m.Id).HasColumnName("ID").UseIdentityColumn();
            e.Property(m => m.Nome).HasColumnName("NOME").HasMaxLength(200).IsRequired();
            e.Property(m => m.Dosagem).HasColumnName("DOSAGEM").HasMaxLength(200);
            e.Property(m => m.Frequencia).HasColumnName("FREQUENCIA").HasMaxLength(200);
            e.Property(m => m.DataInicio).HasColumnName("DATA_INICIO");
            e.Property(m => m.DataFim).HasColumnName("DATA_FIM");
            e.Property(m => m.PetId).HasColumnName("PET_ID");

            e.HasOne(m => m.Pet)
             .WithMany(p => p.Medicamentos)
             .HasForeignKey(m => m.PetId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Alerta>(e =>
        {
            e.ToTable("ALERTAS");
            e.HasKey(a => a.Id);
            e.Property(a => a.Id).HasColumnName("ID").UseIdentityColumn();
            e.Property(a => a.Tipo).HasColumnName("TIPO").HasConversion<string>().HasMaxLength(50);
            e.Property(a => a.Mensagem).HasColumnName("MENSAGEM").HasMaxLength(1000);
            e.Property(a => a.DataAlerta).HasColumnName("DATA_ALERTA");
            e.Property(a => a.Lido).HasColumnName("LIDO").HasDefaultValue(false);
            e.Property(a => a.PetId).HasColumnName("PET_ID");

            e.HasOne(a => a.Pet)
             .WithMany(p => p.Alertas)
             .HasForeignKey(a => a.PetId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Tutor>().HasData(
            new Tutor { Id = 1, Nome = "Maria Silva", Email = "maria@email.com", Telefone = "11999990001" },
            new Tutor { Id = 2, Nome = "João Souza", Email = "joao@email.com", Telefone = "11999990002" }
        );

        modelBuilder.Entity<Clinica>().HasData(
            new Clinica { Id = 1, Nome = "Clínica VetCare", Endereco = "Rua das Flores, 123 - SP", Telefone = "1133330001" },
            new Clinica { Id = 2, Nome = "Hospital Pet Life", Endereco = "Av. Paulista, 456 - SP", Telefone = "1133330002" }
        );

        modelBuilder.Entity<Pet>().HasData(
            new Pet { Id = 1, Nome = "Rex", Especie = "Cão", Raca = "Labrador", DataNascimento = new DateTime(2020, 3, 15), Peso = 28.5m, TutorId = 1 },
            new Pet { Id = 2, Nome = "Mia", Especie = "Gato", Raca = "Siamês", DataNascimento = new DateTime(2021, 7, 10), Peso = 4.2m, TutorId = 2 }
        );
    }
}
