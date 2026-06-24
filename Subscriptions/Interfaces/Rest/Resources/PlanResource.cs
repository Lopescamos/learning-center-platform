namespace si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Resources;

/// <summary>Resource returned for a Plan (isDefault is excluded per specification).</summary>
/// <remarks>Kevin Lopez</remarks>
public record PlanResource(
    int Id,
    string Name,
    int MaxUsers,
    int MonetizationStrategyId);
