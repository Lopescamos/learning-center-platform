namespace pc27426u20241d958.API.Agency.Interfaces.Rest.Resources;

/// <summary>Resource used to create a new Agent.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateAgentResource(
    string RepresentativeFirstName,
    string RepresentativeLastName,
    string ContactPhone,
    string ContactEmail,
    string CompanyName,
    string City,
    string ProvinceOrState,
    string CountryOrRegion);
