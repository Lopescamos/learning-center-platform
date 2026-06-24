using si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.ValueObjects;
using si730pc2u20241d958.API.Shared.Domain.Repositories;

namespace si730pc2u20241d958.API.BoundedContext.Domain.Repositories;

/// <summary>
/// Repository interface for the Aggregate.
/// Declare only the query methods needed for business-rule checks in the command service.
/// The base CRUD methods (AddAsync, FindByIdAsync, etc.) come from IBaseRepository.
/// </summary>
/// <remarks>Author Name</remarks>
public interface IAggregateRepository : IBaseRepository<Aggregate>
{
    // ── Pattern 1: uniqueness by single field (e.g. no duplicate plan name) ─
    /// <summary>Returns true when an aggregate with the given name already exists.</summary>
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);

    // ── Pattern 2: uniqueness by composite key (e.g. customer + vehicleId) ──
    /// <summary>Returns true when the name + category combination already exists.</summary>
    Task<bool> ExistsByNameAndCategoryAsync(string name, ECategory category, CancellationToken cancellationToken);

    // ── Pattern 3: single flag constraint (e.g. only one default plan) ───────
    /// <summary>Returns true when an aggregate with Flag = 1 already exists.</summary>
    Task<bool> ExistsWithFlagAsync(CancellationToken cancellationToken);

    // ── Pattern 4: fixed count limit (e.g. phone used by max 3 agents) ──────
    /// <summary>Counts aggregates that share the given name (used for fixed-limit checks).</summary>
    Task<int> CountByNameAsync(string name, CancellationToken cancellationToken);

    // ── Pattern 5: configurable count limit (e.g. max agents per country) ───
    /// <summary>Counts active aggregates for the given category (used for configurable-limit checks).</summary>
    Task<int> CountByCategoryAsync(ECategory category, CancellationToken cancellationToken);
}
