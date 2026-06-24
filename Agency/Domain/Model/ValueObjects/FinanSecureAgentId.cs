namespace pc27426u20241d958.API.Agency.Domain.Model.ValueObjects;

/// <summary>Business identifier for an Agent in FinanSecure.</summary>
/// <remarks>Kevin Lopez</remarks>
/// <param name="Value">The non-empty Guid value.</param>
public record FinanSecureAgentId(Guid Value)
{
    public FinanSecureAgentId() : this(Guid.NewGuid()) { }
}
