using pc27414u20241d958.API.Services.Domain.Model.Aggregates;
using pc27414u20241d958.API.Services.Interfaces.Rest.Resources;

namespace pc27414u20241d958.API.Services.Interfaces.Rest.Transform;

/// <summary>Assembler that converts a RentalOrder entity into a RentalOrderResource.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class RentalOrderResourceFromEntityAssembler
{
    /// <summary>Converts a RentalOrder entity to its REST resource representation.</summary>
    /// <param name="entity">The rental order entity.</param>
    /// <returns>The REST resource.</returns>
    public static RentalOrderResource ToResourceFromEntity(RentalOrder entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity), "RentalOrder entity cannot be null.");

        return new RentalOrderResource(
            entity.RentalOrderId,
            entity.Customer,
            entity.VehiclesId,
            entity.Plate,
            entity.RequestedAt,
            entity.Address.Street,
            entity.Address.City,
            entity.Address.PostalCode);
    }
}
