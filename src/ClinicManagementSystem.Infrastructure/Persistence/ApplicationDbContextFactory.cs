using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ClinicManagementSystem.Infrastructure.Persistence;

/// <summary>
/// Design-time DbContext factory for EF Core migrations
/// This is used by `dotnet ef` commands to create a DbContext instance
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        
        // Build connection string from environment variables or use defaults
        var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost";
        var port = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";
        var database = Environment.GetEnvironmentVariable("DB_NAME") ?? "clinicms";
        var username = Environment.GetEnvironmentVariable("DB_USER") ?? "harveydevakumar";
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "";
        
        var connectionString = $"Host={host};Port={port};Database={database};Username={username}";
        if (!string.IsNullOrEmpty(password))
        {
            connectionString += $";Password={password}";
        }
        
        optionsBuilder.UseNpgsql(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
