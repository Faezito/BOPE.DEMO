using Microsoft.EntityFrameworkCore;
using Z1.Model;
using Z1.Model.AgendaInterna;
using Z1.Model.Entidades;
using Z1.Model.Interno;

namespace Z3.DataAccess.Database
{
    public class BopeDbContext : DbContext
    {
        public BopeDbContext(DbContextOptions<BopeDbContext> options)
            : base(options)
        {
        }

        public DbSet<LogDeErroModel> LogsDeErro => Set<LogDeErroModel>();
        public DbSet<DataEspecialModel> DatasEspeciais => Set<DataEspecialModel>();
        public DbSet<SetorModel> Setores => Set<SetorModel>();
        public DbSet<EventoModel> Eventos => Set<EventoModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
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

                e.HasIndex(x=> x.Data);
            });
        }
    }
}



//Add-Migration ADD_DATA_DATAESPECIAL -Project Z3.DataAccess -StartupProject BOPE
