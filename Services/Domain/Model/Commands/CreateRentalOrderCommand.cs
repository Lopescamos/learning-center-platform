using pc27414u20241d958.API.Services.Domain.Model.ValueObjects;

namespace pc27414u20241d958.API.Services.Domain.Model.Commands;

/// <summary>Command to create a new rental order.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateRentalOrderCommand(
    string Customer,
    EVehicles VehiclesId,
    string Plate,
    DateTime RequestedAt,
    string Street,
    string City,
    string PostalCode,
    double Amount);
