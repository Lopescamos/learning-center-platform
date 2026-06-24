using Microsoft.EntityFrameworkCore;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;

namespace si730pc2u20241d958.API.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Subscriptions bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the Subscriptions bounded context entity configuration.</summary>
    /// <param name="builder">The model builder instance.</param>
    public static void ApplySubscriptionsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Plan>().HasKey(p => p.Id);
        builder.Entity<Plan>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Plan>().Property(p => p.Name).IsRequired().HasMaxLength(120);
        builder.Entity<Plan>().Property(p => p.MaxUsers).IsRequired();
        builder.Entity<Plan>().Property(p => p.IsDefault).IsRequired();
        builder.Entity<Plan>().Property(p => p.MonetizationStrategyId).IsRequired();
        builder.Entity<Plan>().HasIndex(p => p.Name).IsUnique();
    }
}
