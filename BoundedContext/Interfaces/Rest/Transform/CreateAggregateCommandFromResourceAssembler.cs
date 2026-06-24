using si730pc2u20241d958.API.BoundedContext.Domain.Model.Commands;
using si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Resources;

namespace si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Transform;

/// <summary>
/// Converts a <see cref="CreateAggregateResource"/> into a <see cref="CreateAggregateCommand"/>.
/// If the exam passes a path parameter (e.g. heroId), add it as a second argument here.
/// </summary>
/// <remarks>Author Name</remarks>
public static class CreateAggregateCommandFromResourceAssembler
{
    /// <summary>Maps the incoming HTTP resource to a domain command.</summary>
    /// <param name="resource">The request body resource.</param>
    /// <returns>The mapped create command.</returns>
    public static CreateAggregateCommand ToCommandFromResource(CreateAggregateResource resource)
    {
        if (resource == null) throw new ArgumentNullException(nameof(resource));
        return new CreateAggregateCommand(
            resource.Name,
            resource.Quantity,
            resource.Flag,
            resource.CategoryId,
            resource.FirstName,
            resource.LastName);
    }
}
