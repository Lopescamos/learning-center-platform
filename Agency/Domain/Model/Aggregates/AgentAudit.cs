using pc27426u20241d958.API.Shared.Domain.Model.Entities;

namespace pc27426u20241d958.API.Agency.Domain.Model.Aggregates;

/// <summary>Audit properties for the Agent aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Agent : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
