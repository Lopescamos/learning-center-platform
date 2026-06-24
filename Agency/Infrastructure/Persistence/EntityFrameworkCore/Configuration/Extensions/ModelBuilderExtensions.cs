using Microsoft.EntityFrameworkCore;
using pc27426u20241d958.API.Agency.Domain.Model.Aggregates;

namespace pc27426u20241d958.API.Agency.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Agency bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies Agency entity configurations to the model builder.</summary>
    public static void ApplyAgencyConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Agent>().HasKey(a => a.Id);
        builder.Entity<Agent>().Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();

        builder.Entity<Agent>().OwnsOne(a => a.AgentId, ai =>
        {
            ai.WithOwner().HasForeignKey("Id");
            ai.Property(x => x.Value).HasColumnName("agent_id").IsRequired();
        });

        builder.Entity<Agent>().OwnsOne(a => a.ContactEmail, ce =>
        {
            ce.WithOwner().HasForeignKey("Id");
            ce.Property(x => x.Address).HasColumnName("contact_email").IsRequired();
        });

        builder.Entity<Agent>().OwnsOne(a => a.ContactPhone, cp =>
        {
            cp.WithOwner().HasForeignKey("Id");
            cp.Property(x => x.Number).HasColumnName("contact_phone").IsRequired();
        });

        builder.Entity<Agent>().Property(a => a.RepresentativeFirstName).IsRequired();
        builder.Entity<Agent>().Property(a => a.RepresentativeLastName).IsRequired();
        builder.Entity<Agent>().Property(a => a.CompanyName).IsRequired();
        builder.Entity<Agent>().Property(a => a.City).IsRequired();
        builder.Entity<Agent>().Property(a => a.ProvinceOrState).IsRequired();
        builder.Entity<Agent>().Property(a => a.CountryOrRegion).IsRequired();
    }
}
