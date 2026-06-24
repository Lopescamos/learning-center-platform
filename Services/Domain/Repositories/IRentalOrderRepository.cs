using pc27414u20241d958.API.Services.Domain.Model.Aggregates;
using pc27414u20241d958.API.Services.Domain.Model.ValueObjects;
using pc27414u20241d958.API.Shared.Domain.Repositories;

namespace pc27414u20241d958.API.Services.Domain.Repositories;

/// <summary>Repository interface for the RentalOrder aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IRentalOrderRepository : IBaseRepository<RentalOrder>
{
    /// <summary>Checks if a rental order with the same customer and vehicle already exists.</summary>
    /// <param name="customer">Customer name.</param>
    /// <param name="vehiclesId">Vehicle type.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a duplicate exists.</returns>
    Task<bool> ExistsByCustomerAndVehicleAsync(string customer, EVehicles vehiclesId, CancellationToken cancellationToken);

    /// <summary>Finds a rental order that has the given plate assigned to a different vehicle type.</summary>
    /// <param name="plate">Vehicle plate.</param>
    /// <param name="vehiclesId">Vehicle type to check against.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the plate belongs to a different vehicle type.</returns>
    Task<bool> ExistsByPlateWithDifferentVehicleAsync(string plate, EVehicles vehiclesId, CancellationToken cancellationToken);
}
