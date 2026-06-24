using si730pc2u20241d958.API.Shared.Domain.Repositories;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;

namespace si730pc2u20241d958.API.Subscriptions.Domain.Repositories;

/// <summary>Repository interface for the Plan aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IPlanRepository : IBaseRepository<Plan>
{
    /// <summary>Checks if a plan with the given name already exists.</summary>
    /// <param name="name">Plan name.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a duplicate name exists.</returns>
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);

    /// <summary>Checks if a default plan (isDefault = 1) already exists.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a default plan exists.</returns>
    Task<bool> ExistsDefaultPlanAsync(CancellationToken cancellationToken);
}
