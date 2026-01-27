using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransfereDot.Domain.Entities;

namespace TransfereDot.Infrastructure.Configurations;

public sealed class CarteiraConfiguration : IEntityTypeConfiguration<Carteira>
{
    public void Configure(EntityTypeBuilder<Carteira> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.UsuarioId).IsRequired();
        builder.Property(x => x.Numero).IsRequired().HasMaxLength(8);
        builder.Property(x => x.Agencia).IsRequired().HasMaxLength(4);
        builder.Property(x => x.Ativo).IsRequired();

        builder.ComplexProperty(
            e => e.Dinheiro,
            dinheiro =>
            {
                dinheiro.Property(d => d.Moeda).HasColumnName("Moeda").IsRequired().HasMaxLength(3);
                dinheiro
                    .Property(d => d.Saldo)
                    .HasColumnName("Saldo")
                    .IsRequired()
                    .HasPrecision(18, 2);
            }
        );
    }
}
