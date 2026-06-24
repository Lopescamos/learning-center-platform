using Microsoft.EntityFrameworkCore;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;

namespace si730pc2u20241d958.API.BoundedContext.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// EF Core model configuration for the BoundedContext.
/// Called from AppDbContext.OnModelCreating via builder.ApplyBoundedContextConfiguration().
/// </summary>
/// <remarks>Author Name</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies BoundedContext entity configurations to the model builder.</summary>
    /// <param name="builder">The EF Core model builder.</param>
    public static void ApplyBoundedContextConfiguration(this ModelBuilder builder)
    {
        // ── Primary key (always int, auto-generated) ──────────────────────
        builder.Entity<Aggregate>().HasKey(a => a.Id);
        builder.Entity<Aggregate>().Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();

        // ── Scalar properties ─────────────────────────────────────────────
        builder.Entity<Aggregate>().Property(a => a.Name).IsRequired().HasMaxLength(120);
        builder.Entity<Aggregate>().Property(a => a.Quantity).IsRequired();
        builder.Entity<Aggregate>().Property(a => a.Flag).IsRequired();
        builder.Entity<Aggregate>().Property(a => a.RegisteredAt).IsRequired();

        // ── Enum stored as int (HasConversion<int>()) ─────────────────────
        // This is how EVehicles, EMonetizationStrategy, EContinent are stored.
        builder.Entity<Aggregate>().Property(a => a.CategoryId)
            .IsRequired()
            .HasConversion<int>();

        // ── Owned value object (OwnsOne) ──────────────────────────────────
        // Use this pattern for Address(Street, City, PostalCode),
        // or Name(FirstName, LastName), or any multi-field owned attribute.
        builder.Entity<Aggregate>().OwnsOne(a => a.OwnedName, owned =>
        {
            owned.WithOwner().HasForeignKey("Id");
            owned.Property(o => o.FirstName).HasColumnName("first_name").HasMaxLength(60);
            owned.Property(o => o.LastName).HasColumnName("last_name").HasMaxLength(60);
        });

        // ── Owned VO for business-id types (Guid, long) ──────────────────
        // Use this when the exam has a FinanSecureAgentId(Guid) or HeroId(long):
        // builder.Entity<Aggregate>().OwnsOne(a => a.BusinessId, vo =>
        // {
        //     vo.WithOwner().HasForeignKey("Id");
        //     vo.Property(v => v.Value).HasColumnName("business_id").IsRequired();
        // });

        // ── Unique index (one per "no duplicate" business rule) ───────────
        builder.Entity<Aggregate>().HasIndex(a => a.Name).IsUnique();

        // Multi-column unique index (e.g. customer + vehicleId):
        // builder.Entity<Aggregate>().HasIndex(a => new { a.Name, a.CategoryId }).IsUnique();
    }
}
