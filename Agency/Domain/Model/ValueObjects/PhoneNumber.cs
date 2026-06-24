namespace pc27426u20241d958.API.Agency.Domain.Model.ValueObjects;

/// <summary>Phone number value object.</summary>
/// <remarks>Kevin Lopez</remarks>
/// <param name="Number">The phone number string.</param>
public record PhoneNumber(string Number)
{
    public PhoneNumber() : this(string.Empty) { }

    /// <summary>Returns true when the number has a valid international phone format.</summary>
    public bool IsValid() =>
        !string.IsNullOrWhiteSpace(Number) &&
        System.Text.RegularExpressions.Regex.IsMatch(
            Number,
            @"^\+?[1-9]\d{6,14}$");
}
