using si730pc2u20241d958.API.Shared.Domain.Model.Entities;

namespace si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;

/// <summary>Audit fields for the Plan aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Plan : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
