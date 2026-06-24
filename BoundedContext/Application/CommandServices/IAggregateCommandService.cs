using si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.Commands;
using si730pc2u20241d958.API.Shared.Application.Model;

namespace si730pc2u20241d958.API.BoundedContext.Application.CommandServices;

/// <summary>
/// Command service interface for Aggregate operations.
/// Each exam only requires the Handle(CreateAggregateCommand) method.
/// </summary>
/// <remarks>Author Name</remarks>
public interface IAggregateCommandService
{
    /// <summary>
    /// Handles the creation of a new Aggregate, including all business-rule validation.
    /// </summary>
    /// <param name="command">The create aggregate command with all required fields.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// A <see cref="Result{T}"/> containing the created Aggregate on success,
    /// or a <see cref="BoundedContextError"/> and message on failure.
    /// </returns>
    Task<Result<Aggregate>> Handle(CreateAggregateCommand command, CancellationToken cancellationToken);
}
