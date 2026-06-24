using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using si730pc2u20241d958.API.BoundedContext.Application.CommandServices;
using si730pc2u20241d958.API.BoundedContext.Domain.Model;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.Commands;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.ValueObjects;
using si730pc2u20241d958.API.BoundedContext.Domain.Repositories;
using si730pc2u20241d958.API.Shared.Application.Model;
using si730pc2u20241d958.API.Shared.Domain.Repositories;
using si730pc2u20241d958.API.Shared.Resources.Errors;

namespace si730pc2u20241d958.API.BoundedContext.Application.Internal.CommandServices;

/// <summary>
/// Handles Aggregate command operations.
/// Contains all business-rule validations before persisting the aggregate.
/// Each exam has a different set of rules — keep only the ones you need.
/// </summary>
/// <remarks>Author Name</remarks>
public class AggregateCommandService(
    IAggregateRepository aggregateRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer,
    IConfiguration configuration) : IAggregateCommandService
{
    /// <inheritdoc />
    public async Task<Result<Aggregate>> Handle(
        CreateAggregateCommand command,
        CancellationToken cancellationToken)
    {
        // ── RULE: enum value must be valid (always present when there is an EEnum) ──
        if (!Enum.IsDefined(typeof(ECategory), command.CategoryId))
            return Result<Aggregate>.Failure(BoundedContextError.InvalidCategory,
                localizer[nameof(BoundedContextError.InvalidCategory)]);

        // ── RULE: integer field must be > 0 (e.g. maxUsers, amount) ──────────────
        if (command.Quantity <= 0)
            return Result<Aggregate>.Failure(BoundedContextError.InvalidQuantity,
                localizer[nameof(BoundedContextError.InvalidQuantity)]);

        // ── RULE: flag field must be 0 or 1 (e.g. isDefault) ─────────────────────
        if (command.Flag != 0 && command.Flag != 1)
            return Result<Aggregate>.Failure(BoundedContextError.InvalidFlag,
                localizer[nameof(BoundedContextError.InvalidFlag)]);

        // ── RULE: no duplicate by single field (e.g. no two plans with same name) ─
        if (await aggregateRepository.ExistsByNameAsync(command.Name, cancellationToken))
            return Result<Aggregate>.Failure(BoundedContextError.DuplicateName,
                localizer[nameof(BoundedContextError.DuplicateName)]);

        // ── RULE: no duplicate by composite key (e.g. customer + vehicleId) ───────
        var category = (ECategory)command.CategoryId;
        if (await aggregateRepository.ExistsByNameAndCategoryAsync(command.Name, category, cancellationToken))
            return Result<Aggregate>.Failure(BoundedContextError.DuplicateCombo,
                localizer[nameof(BoundedContextError.DuplicateCombo)]);

        // ── RULE: only one aggregate can have flag = 1 (e.g. one default plan) ────
        if (command.Flag == 1 && await aggregateRepository.ExistsWithFlagAsync(cancellationToken))
            return Result<Aggregate>.Failure(BoundedContextError.SingleDefaultViolation,
                localizer[nameof(BoundedContextError.SingleDefaultViolation)]);

        // ── RULE: fixed limit check (e.g. max 3 phones per company — hardcoded) ───
        const int fixedLimit = 3;
        var countFixed = await aggregateRepository.CountByNameAsync(command.Name, cancellationToken);
        if (countFixed >= fixedLimit)
            return Result<Aggregate>.Failure(BoundedContextError.LimitExceeded,
                localizer[nameof(BoundedContextError.LimitExceeded)]);

        // ── RULE: configurable limit from appsettings (e.g. max agents per country)
        var maxLimit = configuration.GetValue<int>("BoundedContextSettings:MaxLimit", 50);
        var countActive = await aggregateRepository.CountByCategoryAsync(category, cancellationToken);
        if (countActive >= maxLimit)
            return Result<Aggregate>.Failure(BoundedContextError.ActiveLimitExceeded,
                localizer[nameof(BoundedContextError.ActiveLimitExceeded)]);

        // ── RULE: date cannot be in the past (e.g. requestedAt >= today) ──────────
        // if (command.RegisteredAt < DateTime.UtcNow.Date)
        //     return Result<Aggregate>.Failure(BoundedContextError.InvalidRequestedAt,
        //         localizer[nameof(BoundedContextError.InvalidRequestedAt)]);

        // ── Persist ──────────────────────────────────────────────────────────────
        var aggregate = new Aggregate(command);
        try
        {
            await aggregateRepository.AddAsync(aggregate, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Aggregate>.Success(aggregate);
        }
        catch (OperationCanceledException)
        {
            return Result<Aggregate>.Failure(BoundedContextError.OperationCancelled,
                localizer[nameof(BoundedContextError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Aggregate>.Failure(BoundedContextError.DatabaseError,
                localizer[nameof(BoundedContextError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Aggregate>.Failure(BoundedContextError.InternalServerError,
                localizer[nameof(BoundedContextError.InternalServerError)]);
        }
    }
}
