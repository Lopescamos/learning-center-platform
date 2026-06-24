using si730pc2u20241d958.API.Shared.Domain.Model.Entities;

namespace si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;

/// <summary>
/// Audit properties for the Aggregate.
/// Every aggregate root is auditable — CreatedAt and UpdatedAt are
/// automatically set by AuditableEntityInterceptor.
/// </summary>
/// <remarks>Author Name</remarks>
public partial class Aggregate : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
