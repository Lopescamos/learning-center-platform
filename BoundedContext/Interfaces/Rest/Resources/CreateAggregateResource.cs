namespace si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Resources;

/// <summary>
/// Request body resource for creating a new Aggregate.
/// Fields mirror the CreateAggregateCommand parameters.
/// Add or remove fields to match the exact exam specification.
/// </summary>
/// <remarks>Author Name</remarks>
public record CreateAggregateResource(
    string Name,       // required string field (e.g. plan name, customer name)
    int    Quantity,   // required int > 0 (e.g. maxUsers, amount)
    int    Flag,       // flag 0 or 1 (e.g. isDefault)
    int    CategoryId, // maps to ECategory (e.g. monetizationStrategyId, vehiclesId)
    string FirstName,  // first component of owned VO
    string LastName    // second component of owned VO
);
