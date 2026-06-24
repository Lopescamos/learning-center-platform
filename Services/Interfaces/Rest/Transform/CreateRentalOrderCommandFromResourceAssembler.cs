using pc27414u20241d958.API.Services.Domain.Model.Commands;
using pc27414u20241d958.API.Services.Interfaces.Rest.Resources;

namespace pc27414u20241d958.API.Services.Interfaces.Rest.Transform;

/// <summary>Assembler that converts a CreateRentalOrderResource into a CreateRentalOrderCommand.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreateRentalOrderCommandFromResourceAssembler
{
    /// <summary>Converts a resource to a command.</summary>
    /// <param name="resource">The REST resource.</param>
    /// <returns>The domain command.</returns>
    public static CreateRentalOrderCommand ToCommandFromResource(CreateRentalOrderResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource), "CreateRentalOrderResource cannot be null.");

        return new CreateRentalOrderCommand(
            resource.Customer,
            resource.VehiclesId,
            resource.Plate,
            resource.RequestedAt,
            resource.Street,
            resource.City,
            resource.PostalCode,
            resource.Amount);
    }
}
