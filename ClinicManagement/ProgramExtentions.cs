using ClinicManagement.Contexts;
using ClinicManagement.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement;

public static class ProgramExtentions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        var logger =  scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

        var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();
        if (pendingMigrations.Count > 0)
        {
            logger.LogInformation("Applying migrations: {Migrations}", string.Join(", ", pendingMigrations));
            await context.Database.MigrateAsync();
        }
        
        var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
        await ClinicDataSeeder.SeedData(context, filesPath, logger);
    }
}