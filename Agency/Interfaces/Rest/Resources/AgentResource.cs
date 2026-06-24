namespace pc27426u20241d958.API.Agency.Interfaces.Rest.Resources;

/// <summary>Resource returned for an Agent.</summary>
/// <remarks>Kevin Lopez</remarks>
public record AgentResource(
    int Id,
    string AgentId,
    string RepresentativeFirstName,
    string RepresentativeLastName,
    string ContactPhone,
    string ContactEmail,
    string CompanyName,
    string City,
    string ProvinceOrState,
    string CountryOrRegion);
