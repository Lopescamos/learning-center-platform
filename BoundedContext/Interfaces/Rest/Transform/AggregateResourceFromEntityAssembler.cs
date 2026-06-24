using si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;
using si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Resources;

namespace si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Transform;

/// <summary>
/// Converts an <see cref="Aggregate"/> entity into an <see cref="AggregateResource"/>.
/// Only include the fields the exam says to return in the response.
/// </summary>
/// <remarks>Author Name</remarks>
public static class AggregateResourceFromEntityAssembler
{
    /// <summary>Maps the aggregate entity to the response resource.</summary>
    /// <param name="entity">The persisted Aggregate entity.</param>
    /// <returns>The response resource.</returns>
    public static AggregateResource ToResourceFromEntity(Aggregate entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));
        return new AggregateResource(
            entity.Id,
            entity.Name,
            entity.Quantity,
            (int)entity.CategoryId,        // enum → int for the response
            entity.OwnedName.FirstName,
            entity.OwnedName.LastName,
            entity.RegisteredAt);
    }
}
