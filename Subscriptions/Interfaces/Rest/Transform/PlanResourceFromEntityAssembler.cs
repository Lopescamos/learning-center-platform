using si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;
using si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Resources;

namespace si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="Plan"/> entity to a <see cref="PlanResource"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class PlanResourceFromEntityAssembler
{
    /// <summary>Maps the entity to a resource.</summary>
    /// <param name="entity">The Plan entity.</param>
    /// <returns>The mapped resource.</returns>
    public static PlanResource ToResourceFromEntity(Plan entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));
        return new PlanResource(entity.Id, entity.Name, entity.MaxUsers, entity.MonetizationStrategyId);
    }
}
