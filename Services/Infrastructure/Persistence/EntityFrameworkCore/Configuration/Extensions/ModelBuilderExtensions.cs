using Microsoft.EntityFrameworkCore;
using pc27414u20241d958.API.Services.Domain.Model.Aggregates;
using pc27414u20241d958.API.Services.Domain.Model.ValueObjects;

namespace pc27414u20241d958.API.Services.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Model builder extensions for the Services bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies entity configuration for the Services bounded context.</summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyServicesConfiguration(this ModelBuilder builder)
    {
        builder.Entity<RentalOrder>().HasKey(r => r.RentalOrderId);
        builder.Entity<RentalOrder>().Property(r => r.RentalOrderId).IsRequired().ValueGeneratedOnAdd();

        builder.Entity<RentalOrder>().Property(r => r.Customer)
            .IsRequired()
            .HasMaxLength(90);

        builder.Entity<RentalOrder>().Property(r => r.VehiclesId)
            .IsRequired()
            .HasConversion<int>();

        builder.Entity<RentalOrder>().Property(r => r.Plate)
            .HasMaxLength(12);

        builder.Entity<RentalOrder>().Property(r => r.RequestedAt)
            .IsRequired();

        builder.Entity<RentalOrder>().Property(r => r.Amount)
            .IsRequired();

        builder.Entity<RentalOrder>().OwnsOne(r => r.Address, a =>
        {
            a.WithOwner().HasForeignKey("RentalOrderId");
            a.Property(x => x.Street).HasColumnName("AddressStreet").HasMaxLength(40);
            a.Property(x => x.City).HasColumnName("AddressCity").HasMaxLength(40);
            a.Property(x => x.PostalCode).HasColumnName("AddressPostalCode").HasMaxLength(40);
        });

        builder.Entity<RentalOrder>()
            .HasIndex(r => new { r.Customer, r.VehiclesId })
            .IsUnique();
    }
}
