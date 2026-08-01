using BOPE.Z1.Model.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Z5.API.Repository.Configuration
{
    public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
    {
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            builder.ToTable("Pessoas", "dbo");

            builder.HasKey(p => p.PessoaId)
                .HasName("PK_Usuarios");

            builder.Property(p => p.PessoaId)
                .HasColumnName("PessoaID")
                .UseIdentityColumn();

            builder.HasIndex(p => p.Email)
                .IsUnique()
                .HasDatabaseName("UK_Email");

            builder.HasIndex(p => p.Usuario)
                .IsUnique()
                .HasDatabaseName("UK_Usuario");

            builder.Property(p => p.NomeCompleto)
                .IsRequired()
                .HasColumnType("varchar(400)")
                .HasMaxLength(400);

            builder.Property(p => p.Usuario)
                .IsRequired()
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(p => p.Email)
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(p => p.Senha)
                .IsRequired()
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(p => p.CPF)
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

            builder.Property(p => p.TipoId)
                .HasColumnName("TipoID")
                .HasColumnType("int")
                .HasDefaultValue(20);

            builder.Property(p => p.DataNascimento)
                .IsRequired()
                .HasColumnType("date");

            builder.Property(p => p.DataCriacao)
                .IsRequired()
                .HasColumnType("smalldatetime")
                .HasDefaultValueSql("getdate()");

            builder.Property(p => p.DataDeletado)
                .HasColumnType("smalldatetime");

            builder.Property(p => p.DataAlteracao)
                .HasColumnType("smalldatetime");

            builder.Property(p => p.DataSituacaoAlterada)
                .HasColumnType("smalldatetime");

            builder.Property(p => p.SituacaoAnteriorId)
                .HasColumnName("SituacaoAnteriorID")
                .HasColumnType("int");

            builder.Property(p => p.SituacaoId)
                .HasColumnName("SituacaoID")
                .HasColumnType("int");

            builder.Property(p => p.UsuarioLogado)
                .IsRequired()
                .HasColumnType("int");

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

            builder.Property(p => p.UltimaSessao)
                .HasColumnType("smalldatetime");

            builder.Property(p => p.SenhaTemporaria)
                .HasColumnType("bit");

            builder.Property(p => p.EstudaEmCasa)
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(p => p.EstudaRemoto)
                .IsRequired()
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(p => p.CestaBasica)
                .HasColumnType("bit")
                .HasDefaultValue(false);

            builder.Property(p => p.StatusCivilId)
                .HasColumnName("StatusCivilID")
                .HasColumnType("int")
                .HasDefaultValue(1);
        }
    }
}