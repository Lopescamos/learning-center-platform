using pc27414u20241d958.API.Services.Domain.Model.ValueObjects;

namespace pc27414u20241d958.API.Services.Interfaces.Rest.Resources;

/// <summary>Resource returned by the REST API for a rental order.</summary>
/// <remarks>Kevin Lopez</remarks>
public record RentalOrderResource(
    int RentalOrderId,
    string Customer,
    EVehicles VehiclesId,
    string Plate,
    DateTime RequestedAt,
    string Street,
    string City,
    string PostalCode);
