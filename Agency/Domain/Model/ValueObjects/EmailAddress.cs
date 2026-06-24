namespace pc27426u20241d958.API.Agency.Domain.Model.ValueObjects;

/// <summary>Email address value object.</summary>
/// <remarks>Kevin Lopez</remarks>
/// <param name="Address">The email address string.</param>
public record EmailAddress(string Address)
{
    public EmailAddress() : this(string.Empty) { }

    /// <summary>Returns true when the address has a valid e-mail format.</summary>
    public bool IsValid() =>
        !string.IsNullOrWhiteSpace(Address) &&
        System.Text.RegularExpressions.Regex.IsMatch(
            Address,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
}
