using Microsoft.EntityFrameworkCore;
using TransfereDot.Domain.Entities;

namespace TransfereDot.Infrastructure.Contexts;

public sealed class TransfereDotDbContext(DbContextOptions<TransfereDotDbContext> options)
    : DbContext(options)
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Carteira> Carteiras { get; set; }
    public DbSet<Transferencia> Transferencias { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("TransfereDot");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TransfereDotDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
