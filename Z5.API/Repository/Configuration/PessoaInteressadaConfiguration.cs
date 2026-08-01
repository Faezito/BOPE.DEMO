using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z5.API.Repository.Entidades;

namespace Z5.API.Repository.Configuration
{
    public class PessoaInteressadaConfiguration : IEntityTypeConfiguration<PessoaInteressada>
    {
        public void Configure(EntityTypeBuilder<PessoaInteressada> builder)
        {
            // Tabela e Schema
            builder.ToTable("PessoasInteressadas", schema: "interessado");

            // Chave Primária
            builder.HasKey(p => p.PessoaId);

            builder.Property(p => p.PessoaId)
                .HasColumnName("PessoaID")
                .UseIdentityColumn();

            // Propriedades
            builder.Property(p => p.NomeCompleto)
                .IsRequired()
                .HasColumnType("varchar(400)")
                .HasMaxLength(400);

            builder.Property(p => p.Email)
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(p => p.Cpf)
                .HasColumnName("CPF")
                .HasColumnType("varchar(15)")
                .HasMaxLength(15);

            builder.Property(p => p.Telefone)
                .HasColumnType("varchar(15)")
                .HasMaxLength(15);

            builder.Property(p => p.Genero)
                .IsRequired()
                .HasColumnType("varchar(1)")
                .HasMaxLength(1);

            builder.Property(p => p.DataNascimento)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(p => p.FotoPerfilUrl)
                .HasColumnName("FotoPerfilURL")
                .HasColumnType("varchar(max)");

            builder.Property(p => p.FotoPerfilPublicId)
                .HasColumnName("FotoPerfilPublicID")
                .HasColumnType("varchar(max)");

            builder.Property(p => p.ProjetoIndicacaoId)
                .HasColumnName("ProjetoIndicacaoID")
                .HasColumnType("int");

            builder.Property(p => p.EstudoId)
                .HasColumnName("EstudoID")
                .HasColumnType("int");

            builder.Property(p => p.Interessado)
                .IsRequired()
                .HasColumnType("bit");

            builder.Property(p => p.ProfessorId)
                .HasColumnName("ProfessorID")
                .HasColumnType("int");

            builder.Property(p => p.Usuario)
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(p => p.DataCriacao)
                .IsRequired()
                .HasColumnType("smalldatetime");

            builder.Property(p => p.UsuarioLogado)
                .HasColumnType("int");

            builder.Property(p => p.Bairro)
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(p => p.StatusCivilId)
                .HasColumnName("StatusCivilID")
                .HasColumnType("int")
                .HasDefaultValue(1);

            builder.Property(p => p.Deletado)
                .HasColumnType("varchar(1)")
                .HasMaxLength(1);

            builder.Property(p => p.DataDeletado)
                .HasColumnType("smalldatetime");
        }
    }
}