using Microsoft.EntityFrameworkCore;
using pc27414u20241d958.API.Services.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using pc27414u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using pc27414u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace pc27414u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Application database context for the Hertz Platform.</summary>
/// <param name="options">The options for the database context.</param>
/// <remarks>Kevin Lopez</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <summary>Configures the database model.</summary>
    /// <param name="builder">The model builder.</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Services Bounded Context
        builder.ApplyServicesConfiguration();

        // General snake_case naming conventions
        builder.UseSnakeCaseNamingConvention();
    }
}
