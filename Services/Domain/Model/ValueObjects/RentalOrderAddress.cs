namespace pc27414u20241d958.API.Services.Domain.Model.ValueObjects;

/// <summary>Owned value object representing the address for a rental order.</summary>
/// <remarks>Kevin Lopez</remarks>
public record RentalOrderAddress(string Street, string City, string PostalCode)
{
    /// <summary>Initializes an empty address.</summary>
    public RentalOrderAddress() : this(string.Empty, string.Empty, string.Empty) { }
}
