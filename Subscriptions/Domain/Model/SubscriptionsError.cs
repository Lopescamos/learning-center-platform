namespace si730pc2u20241d958.API.Subscriptions.Domain.Model;

/// <summary>Error codes for the Subscriptions bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum SubscriptionsError
{
    None,
    PlanNotFound,
    DuplicatePlanName,
    InvalidMaxUsers,
    InvalidIsDefault,
    DuplicateDefaultPlan,
    InvalidMonetizationStrategy,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
