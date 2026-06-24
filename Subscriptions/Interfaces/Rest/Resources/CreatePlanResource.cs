namespace si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Resources;

/// <summary>Resource for creating a new Plan.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreatePlanResource(
    string Name,
    int MaxUsers,
    int IsDefault,
    int MonetizationStrategyId);
