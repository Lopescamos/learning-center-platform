using si730pc2u20241d958.API.Subscriptions.Domain.Model.Commands;

namespace si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;

/// <summary>Plan aggregate root for the Subscriptions bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Plan
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>Plan name.</summary>
    public string Name { get; private set; }

    /// <summary>Maximum number of users allowed.</summary>
    public int MaxUsers { get; private set; }

    /// <summary>Whether this is the default plan (1) or not (0).</summary>
    public int IsDefault { get; private set; }

    /// <summary>Monetization strategy identifier.</summary>
    public int MonetizationStrategyId { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public Plan()
    {
        Name = string.Empty;
    }

    /// <summary>Creates a Plan from a <see cref="CreatePlanCommand"/>.</summary>
    /// <param name="command">The command containing plan data.</param>
    public Plan(CreatePlanCommand command)
    {
        Name = command.Name;
        MaxUsers = command.MaxUsers;
        IsDefault = command.IsDefault;
        MonetizationStrategyId = command.MonetizationStrategyId;
    }
}
