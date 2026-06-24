namespace si730pc2u20241d958.API.BoundedContext.Domain.Model.Commands;

/// <summary>
/// Command to create a new Aggregate.
/// Parameters mirror the fields the client sends in the POST request body
/// (plus any path parameters like heroId for SuperHero-style exams).
/// Add or remove parameters to match the exact exam specification.
/// </summary>
/// <remarks>Author Name</remarks>
public record CreateAggregateCommand(
    string Name,        // required string (e.g. plan name, customer name)
    int    Quantity,    // required int > 0 (e.g. maxUsers, amount)
    int    Flag,        // flag with values 0 or 1 (e.g. isDefault)
    int    CategoryId,  // int that maps to ECategory enum (e.g. monetizationStrategyId, vehiclesId)
    string FirstName,   // first component of owned value object
    string LastName     // second component of owned value object
);
