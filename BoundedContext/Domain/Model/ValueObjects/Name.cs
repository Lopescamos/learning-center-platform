namespace si730pc2u20241d958.API.BoundedContext.Domain.Model.ValueObjects;

/// <summary>
/// Generic owned value object.
/// Use this pattern for attributes like Address(Street, City, PostalCode),
/// or simple format-validated strings like EmailAddress or PhoneNumber.
/// OwnsOne() is configured in ModelBuilderExtensions.
/// </summary>
/// <remarks>Author Name</remarks>
public record Name(string FirstName, string LastName)
{
    // Parameterless constructor required by EF Core OwnsOne
    public Name() : this(string.Empty, string.Empty) { }

    // Add IsValid() when the value object requires format validation
    // public bool IsValid() => !string.IsNullOrWhiteSpace(FirstName);
}
