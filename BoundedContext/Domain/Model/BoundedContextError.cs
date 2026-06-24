namespace si730pc2u20241d958.API.BoundedContext.Domain.Model;

/// <summary>
/// Error codes for the BoundedContext.
/// Add one value per business rule that can be violated.
/// Common pattern:
///   Duplicate* → 409 Conflict
///   Invalid*   → 400 Bad Request
///   *NotFound  → 404 Not Found
///   *Exceeded  → 409 Conflict
///   Database*  → 500 Internal Server Error
/// </summary>
/// <remarks>Author Name</remarks>
public enum BoundedContextError
{
    None,
    AggregateNotFound,
    DuplicateName,             // no two aggregates with the same name
    DuplicateCombo,            // no duplicate combination (e.g. customer + vehicle)
    InvalidQuantity,           // quantity must be > 0
    InvalidFlag,               // flag must be 0 or 1
    InvalidCategory,           // enum value not defined in ECategory
    SingleDefaultViolation,    // only one aggregate can have flag = 1
    LimitExceeded,             // fixed limit exceeded (e.g. max 3 phones per company)
    ActiveLimitExceeded,       // configurable limit from appsettings exceeded
    InvalidRequestedAt,        // date cannot be in the past
    InvalidEmail,              // email format invalid (for EmailAddress VO)
    InvalidPhone,              // phone format invalid (for PhoneNumber VO)
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
