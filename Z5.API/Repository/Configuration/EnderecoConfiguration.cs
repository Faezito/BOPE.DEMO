using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Z5.API.Repository.Entidades;

namespace Z5.API.Repository.Configuration
{
    public class EnderecoConfiguration : IEntityTypeConfiguration<Endereco>
    {
        public void Configure(EntityTypeBuilder<Endereco> builder)
        {
            // Tabela
            builder.ToTable("Enderecos");

            // Chave Primária
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .UseIdentityColumn();

            // Propriedades
            builder.Property(e => e.Cep)
                .IsRequired()
                .HasColumnType("varchar(10)")
                .HasMaxLength(10);

            builder.Property(e => e.Numero)
                .HasColumnType("varchar(15)")
                .HasMaxLength(15);

            builder.Property(e => e.Rua)
                .IsRequired()
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(e => e.Bairro)
                .IsRequired()
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(e => e.Cidade)
                .IsRequired()
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(e => e.Uf)
                .IsRequired()
                .HasColumnType("varchar(2)")
                .HasMaxLength(2);

            builder.Property(e => e.Estado)
                .IsRequired()
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(e => e.Pais)
                .IsRequired()
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(e => e.Complemento)
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(e => e.Regiao)
                .IsRequired()
                .HasColumnType("varchar(50)")
                .HasMaxLength(50);

            builder.Property(e => e.Referencia)
                .HasColumnType("varchar(150)")
                .HasMaxLength(150);

            builder.Property(e => e.Deletado)
                .HasColumnType("varchar(1)")
                .HasMaxLength(1);
        }
    }
}