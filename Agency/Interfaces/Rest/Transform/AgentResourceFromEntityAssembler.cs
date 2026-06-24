using pc27426u20241d958.API.Agency.Domain.Model.Aggregates;
using pc27426u20241d958.API.Agency.Interfaces.Rest.Resources;

namespace pc27426u20241d958.API.Agency.Interfaces.Rest.Transform;

/// <summary>Assembler that converts an <see cref="Agent"/> entity into an <see cref="AgentResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class AgentResourceFromEntityAssembler
{
    /// <summary>Converts an entity to a resource.</summary>
    public static AgentResource ToResourceFromEntity(Agent entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));
        return new AgentResource(
            entity.Id,
            entity.AgentId.Value.ToString(),
            entity.RepresentativeFirstName,
            entity.RepresentativeLastName,
            entity.ContactPhone.Number,
            entity.ContactEmail.Address,
            entity.CompanyName,
            entity.City,
            entity.ProvinceOrState,
            entity.CountryOrRegion);
    }
}
