using pc27414u20241d958.API.Shared.Domain.Model.Entities;

namespace pc27414u20241d958.API.Services.Domain.Model.Aggregates;

/// <summary>Audit partial for RentalOrder aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class RentalOrder : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
