using Microsoft.EntityFrameworkCore;
using si730pc2u20241d958.API.BoundedContext.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
/// Application database context.
/// OnModelCreating calls ApplyBoundedContextConfiguration() for each bounded context
/// and UseSnakeCaseNamingConvention() to ensure snake_case column/table names.
/// </summary>
/// <remarks>Author Name</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Add one call per bounded context
        builder.ApplyBoundedContextConfiguration();

        // Always last — converts all names to snake_case for MySQL
        builder.UseSnakeCaseNamingConvention();
    }
}
