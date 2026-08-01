using BOPE.Z1.Model.Entidades;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Z1.Model;
using Z1.Model.AgendaInterna;
using Z1.Model.Entidades;
using Z1.Model.Interno;
using Z5.API.Repository.Entidades;

namespace Z5.API.Repository;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<LogDeErroModel> LogsDeErro => Set<LogDeErroModel>();
    public DbSet<DataEspecialModel> DatasEspeciais => Set<DataEspecialModel>();
    public DbSet<SetorModel> Setores => Set<SetorModel>();
    public DbSet<EventoModel> Eventos => Set<EventoModel>();
    public DbSet<Endereco> Enderecos { get; set; }
    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<PessoaJuridica> PessoasJuridicas { get; set; }
    public DbSet<PessoaInteressada> PessoasInteressadas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LogDeErroModel>(entity =>
        {
            entity.ToTable("LogsDeErro");
            entity.HasKey("Id");
            entity.Property(x => x.Erro).HasColumnType("nvarchar(max)");
            entity.Property(x => x.ErroUrl).HasMaxLength(500);
            entity.Property(x => x.DataErro).IsRequired();
        });

        modelBuilder.Entity<SetorModel>(entity =>
        {
            entity.ToTable("Setores");

            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.Pai)
                    .WithMany(x => x.Filhos)
                    .HasForeignKey(x => x.PaiId)
                    .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AnotacaoAgenda>(e =>
        {
            e.ToTable("AnotacoesAgenda");
            e.HasKey(x => x.Id);
            e.Property(x => x.Data)
             .HasColumnType("smalldatetime");

            e.HasIndex(x => x.Data);
        });

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}