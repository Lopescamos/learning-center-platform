using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using si730pc2u20241d958.API.Shared.Application.Model;
using si730pc2u20241d958.API.Shared.Domain.Repositories;
using si730pc2u20241d958.API.Shared.Resources.Errors;
using si730pc2u20241d958.API.Subscriptions.Application.CommandServices;
using si730pc2u20241d958.API.Subscriptions.Domain.Model;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Commands;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.ValueObjects;
using si730pc2u20241d958.API.Subscriptions.Domain.Repositories;

namespace si730pc2u20241d958.API.Subscriptions.Application.Internal.CommandServices;

/// <summary>Implementation of the Plan command service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class PlanCommandService(
    IPlanRepository planRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer) : IPlanCommandService
{
    /// <inheritdoc />
    public async Task<Result<Plan>> Handle(CreatePlanCommand command, CancellationToken cancellationToken)
    {
        // Business rule: maxUsers must be greater than 0
        if (command.MaxUsers <= 0)
            return Result<Plan>.Failure(SubscriptionsError.InvalidMaxUsers,
                localizer[nameof(SubscriptionsError.InvalidMaxUsers)]);

        // Business rule: isDefault must be 0 or 1
        if (command.IsDefault != 0 && command.IsDefault != 1)
            return Result<Plan>.Failure(SubscriptionsError.InvalidIsDefault,
                localizer[nameof(SubscriptionsError.InvalidIsDefault)]);

        // Business rule: monetizationStrategyId must be a valid EMonetizationStrategy value
        if (!Enum.IsDefined(typeof(EMonetizationStrategy), command.MonetizationStrategyId))
            return Result<Plan>.Failure(SubscriptionsError.InvalidMonetizationStrategy,
                localizer[nameof(SubscriptionsError.InvalidMonetizationStrategy)]);

        // Business rule: no duplicate plan names
        if (await planRepository.ExistsByNameAsync(command.Name, cancellationToken))
            return Result<Plan>.Failure(SubscriptionsError.DuplicatePlanName,
                localizer[nameof(SubscriptionsError.DuplicatePlanName)]);

        // Business rule: only one default plan allowed
        if (command.IsDefault == 1 && await planRepository.ExistsDefaultPlanAsync(cancellationToken))
            return Result<Plan>.Failure(SubscriptionsError.DuplicateDefaultPlan,
                localizer[nameof(SubscriptionsError.DuplicateDefaultPlan)]);

        var plan = new Plan(command);
        try
        {
            await planRepository.AddAsync(plan, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Plan>.Success(plan);
        }
        catch (OperationCanceledException)
        {
            return Result<Plan>.Failure(SubscriptionsError.OperationCancelled,
                localizer[nameof(SubscriptionsError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Plan>.Failure(SubscriptionsError.DatabaseError,
                localizer[nameof(SubscriptionsError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Plan>.Failure(SubscriptionsError.InternalServerError,
                localizer[nameof(SubscriptionsError.InternalServerError)]);
        }
    }
}
