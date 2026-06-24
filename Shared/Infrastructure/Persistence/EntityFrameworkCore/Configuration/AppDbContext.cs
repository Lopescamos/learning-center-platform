using Microsoft.EntityFrameworkCore;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using si730pc2u20241d958.API.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Application database context for travelers.io.</summary>
/// <remarks>Kevin Lopez</remarks>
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
        builder.ApplySubscriptionsConfiguration();
        builder.UseSnakeCaseNamingConvention();
    }
}
