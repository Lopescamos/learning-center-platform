using si730pc2u20241d958.API.Subscriptions.Domain.Model.Commands;
using si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Resources;

namespace si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="CreatePlanResource"/> into a <see cref="CreatePlanCommand"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreatePlanCommandFromResourceAssembler
{
    /// <summary>Maps the resource to a command.</summary>
    /// <param name="resource">The incoming resource.</param>
    /// <returns>The mapped command.</returns>
    public static CreatePlanCommand ToCommandFromResource(CreatePlanResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));
        return new CreatePlanCommand(
            resource.Name,
            resource.MaxUsers,
            resource.IsDefault,
            resource.MonetizationStrategyId);
    }
}
