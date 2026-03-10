using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ApiDocumentationApp.Data;

public class ApiDocumentationDbContextFactory : IDesignTimeDbContextFactory<ApiDocumentationDbContext>
{
    public ApiDocumentationDbContext CreateDbContext(string[] args)
    {
        // When running from project dir (e.g. dotnet ef), appsettings.json is in current dir
        var basePath = Directory.GetCurrentDirectory();
        if (!File.Exists(Path.Combine(basePath, "appsettings.json")))
            basePath = Path.Combine(basePath, "..");
        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<ApiDocumentationDbContext>();
        var connectionString = config.GetConnectionString("ApiDocumentationDb");
        if (string.IsNullOrEmpty(connectionString))
            throw new InvalidOperationException("Connection string 'ApiDocumentationDb' not found.");
        optionsBuilder.UseSqlServer(connectionString);

        return new ApiDocumentationDbContext(optionsBuilder.Options);
    }
}
