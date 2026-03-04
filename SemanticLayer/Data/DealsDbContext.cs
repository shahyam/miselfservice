using Microsoft.EntityFrameworkCore;
using SemanticLayer.Models;

namespace SemanticLayer.Data;

public class DealsDbContext : DbContext
{
    public DealsDbContext(DbContextOptions<DealsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Deal> Deals => Set<Deal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Deal>(entity =>
        {
            entity.HasKey(d => d.DealId);
            entity.Property(d => d.DealId).HasMaxLength(64);
            entity.Property(d => d.CoManagers).HasMaxLength(512);
            entity.Property(d => d.Notes).HasMaxLength(512);
        });
    }
}
