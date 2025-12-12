using BidSight.Infrastructure.ReadModels;
using Microsoft.EntityFrameworkCore;

namespace BidSight.Infrastructure;

public class ReadModelDbContext : DbContext
{
    public ReadModelDbContext(DbContextOptions<ReadModelDbContext> options) : base(options)
    {
    }
    public ReadModelDbContext() { }
    public DbSet<ProviderReadModel> Providers { get; set; }
    public DbSet<ProjectionOffset> ProjectionOffsets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ProviderReadModel>(entity =>
        {
            entity.HasKey(e => new { e.ProviderId, e.Date });
        });
        
        modelBuilder.Entity<ProjectionOffset>(entity =>
        {
            entity.HasKey(e => e.ProjectionName);
        });
    }
}