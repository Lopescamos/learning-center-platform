namespace si730pc2u20241d958.API.Subscriptions.Domain.Model.Commands;

/// <summary>Command to create a new Plan.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreatePlanCommand(
    string Name,
    int MaxUsers,
    int IsDefault,
    int MonetizationStrategyId);
