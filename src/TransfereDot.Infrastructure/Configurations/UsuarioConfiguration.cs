using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransfereDot.Domain.Entities;

namespace TransfereDot.Infrastructure.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nome).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Ativo).IsRequired().HasMaxLength(100);

        builder.HasOne(e => e.Carteira).WithOne().HasForeignKey<Carteira>(c => c.UsuarioId);

        builder.ComplexProperty(
            e => e.Email,
            email =>
            {
                email
                    .Property(e => e.Endereco)
                    .HasColumnName("Email")
                    .IsRequired()
                    .HasMaxLength(100);
            }
        );
        builder.ComplexProperty(
            e => e.Endereco,
            endereco =>
            {
                endereco
                    .Property(e => e.Logradouro)
                    .HasColumnName("Logradouro")
                    .IsRequired()
                    .HasMaxLength(100);
                endereco
                    .Property(e => e.Numero)
                    .HasColumnName("Numero")
                    .IsRequired()
                    .HasMaxLength(10);
                endereco
                    .Property(e => e.Bairro)
                    .HasColumnName("Bairro")
                    .IsRequired()
                    .HasMaxLength(50);
                endereco
                    .Property(e => e.Cidade)
                    .HasColumnName("Cidade")
                    .IsRequired()
                    .HasMaxLength(50);
                endereco
                    .Property(e => e.Estado)
                    .HasColumnName("Estado")
                    .IsRequired()
                    .HasMaxLength(2);
                endereco.Property(e => e.Complemento).HasColumnName("Complemento").HasMaxLength(50);
                endereco.Property(e => e.Cep).HasColumnName("Cep").IsRequired().HasMaxLength(8);
            }
        );
    }
}
