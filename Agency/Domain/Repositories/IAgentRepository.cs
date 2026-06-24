using pc27426u20241d958.API.Agency.Domain.Model.Aggregates;
using pc27426u20241d958.API.Agency.Domain.Model.ValueObjects;
using pc27426u20241d958.API.Shared.Domain.Repositories;

namespace pc27426u20241d958.API.Agency.Domain.Repositories;

/// <summary>Repository interface for the Agent aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IAgentRepository : IBaseRepository<Agent>
{
    /// <summary>Checks whether an agent contact (first+last name) already exists for a company in a country.</summary>
    Task<bool> ExistsByNameAndCompanyAndCountryAsync(
        string firstName, string lastName, string companyName, string countryOrRegion,
        CancellationToken cancellationToken);

    /// <summary>Counts distinct agents that share the given phone in the given company.</summary>
    Task<int> CountByPhoneAndCompanyAsync(
        PhoneNumber phone, string companyName,
        CancellationToken cancellationToken);

    /// <summary>Counts active agents for a company in a country/region.</summary>
    Task<int> CountByCompanyAndCountryAsync(
        string companyName, string countryOrRegion,
        CancellationToken cancellationToken);
}
