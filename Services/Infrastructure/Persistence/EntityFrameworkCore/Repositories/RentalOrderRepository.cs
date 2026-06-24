using Microsoft.EntityFrameworkCore;
using pc27414u20241d958.API.Services.Domain.Model.Aggregates;
using pc27414u20241d958.API.Services.Domain.Model.ValueObjects;
using pc27414u20241d958.API.Services.Domain.Repositories;
using pc27414u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using pc27414u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace pc27414u20241d958.API.Services.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Repository implementation for RentalOrder aggregate.</summary>
/// <param name="context">The application database context.</param>
/// <remarks>Kevin Lopez</remarks>
public class RentalOrderRepository(AppDbContext context)
    : BaseRepository<RentalOrder>(context), IRentalOrderRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByCustomerAndVehicleAsync(string customer, EVehicles vehiclesId, CancellationToken cancellationToken)
    {
        return await context.Set<RentalOrder>()
            .AnyAsync(r => r.Customer == customer && r.VehiclesId == vehiclesId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsByPlateWithDifferentVehicleAsync(string plate, EVehicles vehiclesId, CancellationToken cancellationToken)
    {
        return await context.Set<RentalOrder>()
            .AnyAsync(r => r.Plate == plate && r.VehiclesId != vehiclesId, cancellationToken);
    }
}
