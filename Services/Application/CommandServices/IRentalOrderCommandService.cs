using pc27414u20241d958.API.Services.Domain.Model.Aggregates;
using pc27414u20241d958.API.Services.Domain.Model.Commands;
using pc27414u20241d958.API.Shared.Application.Model;

namespace pc27414u20241d958.API.Services.Application.CommandServices;

/// <summary>Command service interface for RentalOrder operations.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IRentalOrderCommandService
{
    /// <summary>Handles the creation of a new rental order.</summary>
    /// <param name="command">The create rental order command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Result containing the created rental order or an error.</returns>
    Task<Result<RentalOrder>> Handle(CreateRentalOrderCommand command, CancellationToken cancellationToken);
}
