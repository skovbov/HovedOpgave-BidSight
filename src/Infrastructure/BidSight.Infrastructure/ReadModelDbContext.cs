using BidSight.Infrastructure.ReadModels;
using Microsoft.EntityFrameworkCore;

namespace BidSight.Infrastructure;

public class ReadModelDbContext : DbContext
{
    public ReadModelDbContext(DbContextOptions<ReadModelDbContext> options) : base(options)
    {
    }
    
    public DbSet<ProviderReadModel> Providers => Set<ProviderReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProviderReadModel>(entity =>
        {
            entity.HasKey(e => new { e.ProviderId, e.Date });
        });
    }
}