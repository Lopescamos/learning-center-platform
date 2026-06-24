namespace pc27414u20241d958.API.Services.Domain.Model;

/// <summary>Error codes for the Services bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum ServicesError
{
    None,
    RentalOrderNotFound,
    DuplicateCustomerAndVehicle,
    InvalidAmount,
    InvalidRequestedAt,
    DuplicatePlateForDifferentVehicle,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
