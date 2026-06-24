namespace pc27426u20241d958.API.Agency.Domain.Model.Commands;

/// <summary>Command to register a new Agent in FinanSecure.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateAgentCommand(
    string RepresentativeFirstName,
    string RepresentativeLastName,
    string ContactPhone,
    string ContactEmail,
    string CompanyName,
    string City,
    string ProvinceOrState,
    string CountryOrRegion);
