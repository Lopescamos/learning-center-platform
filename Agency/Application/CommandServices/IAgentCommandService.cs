using pc27426u20241d958.API.Agency.Domain.Model.Aggregates;
using pc27426u20241d958.API.Agency.Domain.Model.Commands;
using pc27426u20241d958.API.Shared.Application.Model;

namespace pc27426u20241d958.API.Agency.Application.CommandServices;

/// <summary>Command service interface for Agent operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IAgentCommandService
{
    /// <summary>Handles the creation of a new Agent.</summary>
    /// <param name="command">The create agent command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A <see cref="Result{Agent}"/> with the created agent or an error.</returns>
    Task<Result<Agent>> Handle(CreateAgentCommand command, CancellationToken cancellationToken);
}
