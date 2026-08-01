using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z5.API.Repository.Entidades;

namespace Z5.API.Repository.Configuration
{
    public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
    {
        public void Configure(EntityTypeBuilder<Paciente> builder)
        {
            builder.ToTable("Pacientes", schema: "atendimentos");

            builder.HasKey(p => p.PacienteId);

            builder.Property(p => p.PacienteId)
                .HasColumnName("PacienteID")
                .UseIdentityColumn();

            builder.Property(p => p.NomeCompleto)
                .HasColumnType("varchar(300)")
                .HasMaxLength(300);

            builder.Property(p => p.Genero)
                .IsRequired()
                .HasColumnType("varchar(1)")
                .HasMaxLength(1);

            builder.Property(p => p.Telefone)
                .HasColumnType("varchar(20)")
                .HasMaxLength(20);

            builder.Property(p => p.DataNascimento)
                .HasColumnType("date");
        }
    }
}