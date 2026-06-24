namespace si730pc2u20241d958.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>Valid monetization strategies for a Plan.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum EMonetizationStrategy
{
    MonthlySubscription = 1,
    YearlySubscription = 2,
    PerTransactionFee = 3,
    OneTimePurchase = 4
}
