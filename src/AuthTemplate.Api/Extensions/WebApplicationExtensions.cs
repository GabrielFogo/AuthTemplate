using AuthTemplate.Api.Middlewares;
using AuthTemplate.Infrastructure.Persistence;
using AuthTemplate.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace AuthTemplate.Api.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<LoggingMiddleware>();
        app.UseMiddleware<ResponseStandardizationMiddleware>();

        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    public static async Task InitializeDatabaseAsync(this IServiceProvider services, bool applyMigrations)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (applyMigrations)
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        await seeder.SeedAsync();
    }
}
