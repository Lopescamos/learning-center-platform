using Microsoft.EntityFrameworkCore;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using si730pc2u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;
using si730pc2u20241d958.API.Subscriptions.Domain.Repositories;

namespace si730pc2u20241d958.API.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the Plan aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public class PlanRepository(AppDbContext context) : BaseRepository<Plan>(context), IPlanRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
        => await Context.Set<Plan>().AnyAsync(p => p.Name == name, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> ExistsDefaultPlanAsync(CancellationToken cancellationToken)
        => await Context.Set<Plan>().AnyAsync(p => p.IsDefault == 1, cancellationToken);
}
