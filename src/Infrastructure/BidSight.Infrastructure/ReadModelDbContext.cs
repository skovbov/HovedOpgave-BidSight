using BidSight.Infrastructure.ReadModels;
using Microsoft.EntityFrameworkCore;

namespace BidSight.Infrastructure;

public class ReadModelDbContext : DbContext
{
    public ReadModelDbContext(DbContextOptions<ReadModelDbContext> options) : base(options) { }
    public ReadModelDbContext() { }
    public DbSet<ProviderReadModel> Providers { get; set; }
    public DbSet<ResourceReadModel> Resources { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProviderReadModel>(entity =>
        {
            entity.HasKey(e => new { e.ProviderId, e.Date });
        });

        modelBuilder.Entity<ResourceReadModel>(entity =>
        {
            entity.HasKey(e => new { e.ResourceId, e.Date });
        });
    }
}