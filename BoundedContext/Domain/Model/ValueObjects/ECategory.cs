namespace si730pc2u20241d958.API.BoundedContext.Domain.Model.ValueObjects;

/// <summary>
/// Enumeration value object for the BoundedContext.
/// Stored in the database as int via HasConversion&lt;int&gt;().
/// Replace values with those from the exam specification.
/// </summary>
/// <remarks>Author Name</remarks>
public enum ECategory
{
    // Add enum values as specified in the exam, starting at 1
    TypeA = 1,
    TypeB = 2,
    TypeC = 3
}
