using Microsoft.EntityFrameworkCore;
using pc27426u20241d958.API.Agency.Domain.Model.Aggregates;
using pc27426u20241d958.API.Agency.Domain.Model.ValueObjects;
using pc27426u20241d958.API.Agency.Domain.Repositories;
using pc27426u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using pc27426u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace pc27426u20241d958.API.Agency.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core implementation of <see cref="IAgentRepository"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public class AgentRepository(AppDbContext context)
    : BaseRepository<Agent>(context), IAgentRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByNameAndCompanyAndCountryAsync(
        string firstName, string lastName, string companyName, string countryOrRegion,
        CancellationToken cancellationToken)
    {
        return await Context.Set<Agent>().AnyAsync(a =>
            a.RepresentativeFirstName == firstName &&
            a.RepresentativeLastName == lastName &&
            a.CompanyName == companyName &&
            a.CountryOrRegion == countryOrRegion,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CountByPhoneAndCompanyAsync(
        PhoneNumber phone, string companyName,
        CancellationToken cancellationToken)
    {
        return await Context.Set<Agent>().CountAsync(a =>
            a.ContactPhone == phone &&
            a.CompanyName == companyName,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CountByCompanyAndCountryAsync(
        string companyName, string countryOrRegion,
        CancellationToken cancellationToken)
    {
        return await Context.Set<Agent>().CountAsync(a =>
            a.CompanyName == companyName &&
            a.CountryOrRegion == countryOrRegion,
            cancellationToken);
    }
}
