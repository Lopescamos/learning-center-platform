using pc27426u20241d958.API.Agency.Domain.Model.Commands;
using pc27426u20241d958.API.Agency.Interfaces.Rest.Resources;

namespace pc27426u20241d958.API.Agency.Interfaces.Rest.Transform;

/// <summary>Assembler that converts a <see cref="CreateAgentResource"/> into a <see cref="CreateAgentCommand"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreateAgentCommandFromResourceAssembler
{
    /// <summary>Converts a resource to a command.</summary>
    public static CreateAgentCommand ToCommandFromResource(CreateAgentResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));
        return new CreateAgentCommand(
            resource.RepresentativeFirstName,
            resource.RepresentativeLastName,
            resource.ContactPhone,
            resource.ContactEmail,
            resource.CompanyName,
            resource.City,
            resource.ProvinceOrState,
            resource.CountryOrRegion);
    }
}
