using Microsoft.EntityFrameworkCore;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.ValueObjects;
using si730pc2u20241d958.API.BoundedContext.Domain.Repositories;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace si730pc2u20241d958.API.BoundedContext.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IAggregateRepository"/>.
/// Implements only the query methods declared in the interface.
/// Base CRUD operations (AddAsync, FindByIdAsync, etc.) come from BaseRepository.
/// </summary>
/// <remarks>Author Name</remarks>
public class AggregateRepository(AppDbContext context)
    : BaseRepository<Aggregate>(context), IAggregateRepository
{
    /// <inheritdoc />
    /// <remarks>Pattern 1 — used when exam says "no two X with the same name".</remarks>
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        => await Context.Set<Aggregate>().AnyAsync(a => a.Name == name, cancellationToken);

    /// <inheritdoc />
    /// <remarks>Pattern 2 — used when exam says "no duplicate combination of A and B".</remarks>
    public async Task<bool> ExistsByNameAndCategoryAsync(
        string name, ECategory category, CancellationToken cancellationToken)
        => await Context.Set<Aggregate>().AnyAsync(
            a => a.Name == name && a.CategoryId == category, cancellationToken);

    /// <inheritdoc />
    /// <remarks>Pattern 3 — used when exam says "only one aggregate can have flag = 1".</remarks>
    public async Task<bool> ExistsWithFlagAsync(CancellationToken cancellationToken)
        => await Context.Set<Aggregate>().AnyAsync(a => a.Flag == 1, cancellationToken);

    /// <inheritdoc />
    /// <remarks>Pattern 4 — used for fixed limit checks (hardcoded number, e.g. max 3).</remarks>
    public async Task<int> CountByNameAsync(string name, CancellationToken cancellationToken)
        => await Context.Set<Aggregate>().CountAsync(a => a.Name == name, cancellationToken);

    /// <inheritdoc />
    /// <remarks>Pattern 5 — used for configurable limit checks (value from appsettings).</remarks>
    public async Task<int> CountByCategoryAsync(ECategory category, CancellationToken cancellationToken)
        => await Context.Set<Aggregate>().CountAsync(a => a.CategoryId == category, cancellationToken);
}
