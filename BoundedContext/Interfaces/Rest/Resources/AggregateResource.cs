namespace si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Resources;

/// <summary>
/// Response resource for an Aggregate.
/// Include only the fields the exam says to return.
/// Commonly excluded: flag (isDefault), amount, audit fields (createdAt, updatedAt).
/// </summary>
/// <remarks>Author Name</remarks>
public record AggregateResource(
    int    Id,
    string Name,
    int    Quantity,
    int    CategoryId, // returned as int (the enum numeric value)
    string FirstName,
    string LastName,
    DateTime RegisteredAt
);
