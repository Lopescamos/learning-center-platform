using si730pc2u20241d958.API.Shared.Application.Model;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Commands;

namespace si730pc2u20241d958.API.Subscriptions.Application.CommandServices;

/// <summary>Command service interface for Plan operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IPlanCommandService
{
    /// <summary>Handles the creation of a new Plan.</summary>
    /// <param name="command">The create plan command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the created Plan or an error.</returns>
    Task<Result<Plan>> Handle(CreatePlanCommand command, CancellationToken cancellationToken);
}
