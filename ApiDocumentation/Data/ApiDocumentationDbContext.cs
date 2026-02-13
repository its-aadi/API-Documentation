using Microsoft.EntityFrameworkCore;

namespace ApiDocumentation.Data;

public class ApiDocumentationDbContext : DbContext
{
    public ApiDocumentationDbContext(DbContextOptions<ApiDocumentationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppConfigurationEntity> AppConfiguration => Set<AppConfigurationEntity>();
    public DbSet<ProjectConfigurationEntity> ProjectConfiguration => Set<ProjectConfigurationEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppConfigurationEntity>(e =>
        {
            e.ToTable("AppConfiguration");
            e.HasKey(x => x.Id);
        });

        modelBuilder.Entity<ProjectConfigurationEntity>(e =>
        {
            e.ToTable("ProjectConfiguration");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Name).IsUnique();
        });
    }
}
