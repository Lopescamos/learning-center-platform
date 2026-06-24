using pc27426u20241d958.API.Agency.Domain.Model.Commands;
using pc27426u20241d958.API.Agency.Domain.Model.ValueObjects;

namespace pc27426u20241d958.API.Agency.Domain.Model.Aggregates;

/// <summary>Agent aggregate root for the Agency bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Agent
{
    public Agent() { }

    /// <summary>Creates a new Agent from a <see cref="CreateAgentCommand"/>.</summary>
    public Agent(CreateAgentCommand command)
    {
        AgentId = new FinanSecureAgentId();
        RepresentativeFirstName = command.RepresentativeFirstName;
        RepresentativeLastName = command.RepresentativeLastName;
        ContactPhone = new PhoneNumber(command.ContactPhone);
        ContactEmail = new EmailAddress(command.ContactEmail);
        CompanyName = command.CompanyName;
        City = command.City;
        ProvinceOrState = command.ProvinceOrState;
        CountryOrRegion = command.CountryOrRegion;
    }

    public int Id { get; }
    public FinanSecureAgentId AgentId { get; private set; } = new();
    public string RepresentativeFirstName { get; private set; } = string.Empty;
    public string RepresentativeLastName { get; private set; } = string.Empty;
    public PhoneNumber ContactPhone { get; private set; } = new();
    public EmailAddress ContactEmail { get; private set; } = new();
    public string CompanyName { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string ProvinceOrState { get; private set; } = string.Empty;
    public string CountryOrRegion { get; private set; } = string.Empty;
}
