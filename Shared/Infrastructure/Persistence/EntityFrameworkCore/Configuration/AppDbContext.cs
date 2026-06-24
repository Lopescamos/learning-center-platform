using Microsoft.EntityFrameworkCore;
using pc27426u20241d958.API.Agency.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using pc27426u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using pc27426u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

namespace pc27426u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Application database context for FinanSecure.</summary>
/// <remarks>Kevin Lopez</remarks>
/// <param name="options">Database context options.</param>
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

        // Agency Context
        builder.ApplyAgencyConfiguration();

        // General Naming Convention
        builder.UseSnakeCaseNamingConvention();
    }
}
