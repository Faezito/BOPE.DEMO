using BOPE.Z1.Model.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Z5.API.Repository.Configuration;

public class PessoaJuridicaConfiguration : IEntityTypeConfiguration<PessoaJuridica>
{
    public void Configure(EntityTypeBuilder<PessoaJuridica> builder)
    {
        // Tabela
        builder.ToTable("PessoasJuridicas", "dbo");

        // Chave Primária
        builder.HasKey(p => p.PessoaJuridicaId);

        builder.Property(p => p.PessoaJuridicaId)
            .HasColumnName("PessoaJuridicaID")
            .UseIdentityColumn(5000, 1);

        // Propriedades
        builder.Property(p => p.NomeFantasia)
            .HasColumnType("varchar(50)")
            .HasMaxLength(50);

        builder.Property(p => p.NomeEmpresarial)
            .HasColumnType("varchar(50)")
            .HasMaxLength(50);

        builder.Property(p => p.Registro)
            .HasColumnType("varchar(20)")
            .HasMaxLength(20);

        builder.Property(p => p.Cnpj)
            .HasColumnName("CNPJ")
            .HasColumnType("varchar(20)")
            .HasMaxLength(20);

        builder.Property(p => p.Telefone)
            .HasColumnType("varchar(20)")
            .HasMaxLength(20);

        builder.Property(p => p.Email)
            .HasColumnType("varchar(50)")
            .HasMaxLength(50);

        builder.Property(p => p.AreaId)
            .HasColumnName("AreaID")
            .IsRequired()
            .HasColumnType("int");

        builder.Property(p => p.Ativo)
            .IsRequired()
            .HasColumnType("bit");

        builder.Property(p => p.Endereco)
            .HasColumnType("varchar(355)")
            .HasMaxLength(355);

        builder.Property(p => p.Bairro)
            .HasColumnType("varchar(100)")
            .HasMaxLength(100);

        builder.Property(p => p.Cidade)
            .HasColumnType("varchar(150)")
            .HasMaxLength(150);

        builder.Property(p => p.Estado)
            .HasColumnType("varchar(150)")
            .HasMaxLength(150);

        builder.Property(p => p.Uf)
            .HasColumnName("UF")
            .HasColumnType("varchar(2)")
            .HasMaxLength(2);

        builder.Property(p => p.Regiao)
            .HasColumnType("varchar(100)")
            .HasMaxLength(100);

        builder.Property(p => p.Cep)
            .HasColumnName("CEP")
            .HasColumnType("varchar(20)")
            .HasMaxLength(20);

        builder.Property(p => p.UsuarioLogado)
            .IsRequired()
            .HasColumnType("int");

        builder.Property(p => p.DataAlteracao)
            .IsRequired()
            .HasColumnType("smalldatetime");

        builder.Property(p => p.DataDeletado)
            .HasColumnType("smalldatetime");
    }
}