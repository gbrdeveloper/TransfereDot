using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransfereDot.Domain.Entities;

namespace TransfereDot.Infrastructure.Configurations;

public sealed class TransferenciaConfiguration : IEntityTypeConfiguration<Transferencia>
{
    public void Configure(EntityTypeBuilder<Transferencia> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.ContaOrigemId).IsRequired();
        builder.Property(t => t.ContaDestinoId);
        builder.Property(t => t.Descricao).HasMaxLength(200);
        builder.Property(t => t.DataTransacao).IsRequired();
        builder.Property(t => t.Cancelada).IsRequired();
        builder.Property(t => t.Tipo).HasConversion<int>().HasColumnType("int").IsRequired();
        builder.ComplexProperty(
            t => t.Dinheiro,
            dinheiro =>
            {
                dinheiro.Property(d => d.Moeda).HasColumnName("Moeda").IsRequired().HasMaxLength(3);
                dinheiro
                    .Property(d => d.Saldo)
                    .HasColumnName("Valor")
                    .IsRequired()
                    .HasPrecision(18, 2);
            }
        );
    }
}
