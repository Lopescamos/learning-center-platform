using System.ComponentModel.DataAnnotations;
using pc27414u20241d958.API.Services.Domain.Model.ValueObjects;

namespace pc27414u20241d958.API.Services.Interfaces.Rest.Resources;

/// <summary>Resource used to create a new rental order via the REST API.</summary>
/// <remarks>Kevin Lopez</remarks>
public record CreateRentalOrderResource(
    [Required][MaxLength(90)] string Customer,
    [Required] EVehicles VehiclesId,
    [MaxLength(12)] string Plate,
    [Required] DateTime RequestedAt,
    [Required][MaxLength(40)] string Street,
    [Required][MaxLength(40)] string City,
    [Required][MaxLength(40)] string PostalCode,
    [Required] double Amount);
