using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using pc27414u20241d958.API.Services.Application.CommandServices;
using pc27414u20241d958.API.Services.Domain.Model;
using pc27414u20241d958.API.Services.Domain.Model.Aggregates;
using pc27414u20241d958.API.Services.Domain.Model.Commands;
using pc27414u20241d958.API.Services.Domain.Repositories;
using pc27414u20241d958.API.Shared.Application.Model;
using pc27414u20241d958.API.Shared.Domain.Repositories;
using pc27414u20241d958.API.Shared.Resources.Errors;

namespace pc27414u20241d958.API.Services.Application.Internal.CommandServices;

/// <summary>Implementation of the rental order command service.</summary>
/// <param name="rentalOrderRepository">Rental order repository.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="localizer">String localizer for error messages.</param>
/// <remarks>Kevin Lopez</remarks>
public class RentalOrderCommandService(
    IRentalOrderRepository rentalOrderRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer)
    : IRentalOrderCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<RentalOrder>> Handle(CreateRentalOrderCommand command, CancellationToken cancellationToken)
    {
        // Rule: amount cannot be zero
        if (command.Amount <= 0)
            return Result<RentalOrder>.Failure(ServicesError.InvalidAmount,
                _localizer[nameof(ServicesError.InvalidAmount)]);

        // Rule: requestedAt cannot be in the past
        if (command.RequestedAt < DateTime.Now)
            return Result<RentalOrder>.Failure(ServicesError.InvalidRequestedAt,
                _localizer[nameof(ServicesError.InvalidRequestedAt)]);

        // Rule: no duplicate customer + vehiclesId combination
        if (await rentalOrderRepository.ExistsByCustomerAndVehicleAsync(command.Customer, command.VehiclesId, cancellationToken))
            return Result<RentalOrder>.Failure(ServicesError.DuplicateCustomerAndVehicle,
                _localizer[nameof(ServicesError.DuplicateCustomerAndVehicle)]);

        // Rule: plate cannot belong to a different vehicle type
        if (await rentalOrderRepository.ExistsByPlateWithDifferentVehicleAsync(command.Plate, command.VehiclesId, cancellationToken))
            return Result<RentalOrder>.Failure(ServicesError.DuplicatePlateForDifferentVehicle,
                _localizer[nameof(ServicesError.DuplicatePlateForDifferentVehicle)]);

        var rentalOrder = new RentalOrder(command);
        try
        {
            await rentalOrderRepository.AddAsync(rentalOrder, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<RentalOrder>.Success(rentalOrder);
        }
        catch (OperationCanceledException)
        {
            return Result<RentalOrder>.Failure(ServicesError.OperationCancelled,
                _localizer[nameof(ServicesError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<RentalOrder>.Failure(ServicesError.DatabaseError,
                _localizer[nameof(ServicesError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<RentalOrder>.Failure(ServicesError.InternalServerError,
                _localizer[nameof(ServicesError.InternalServerError)]);
        }
    }
}
