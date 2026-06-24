using pc27414u20241d958.API.Services.Domain.Model.Commands;
using pc27414u20241d958.API.Services.Domain.Model.ValueObjects;

namespace pc27414u20241d958.API.Services.Domain.Model.Aggregates;

/// <summary>Aggregate root representing a rental order at Hertz.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class RentalOrder
{
    /// <summary>Default constructor required by EF Core.</summary>
    public RentalOrder()
    {
        Customer = string.Empty;
        Plate = string.Empty;
        Address = new RentalOrderAddress();
    }

    /// <summary>Constructs a rental order from a create command.</summary>
    /// <param name="command">The create command.</param>
    public RentalOrder(CreateRentalOrderCommand command)
    {
        Customer = command.Customer;
        VehiclesId = command.VehiclesId;
        Plate = command.Plate;
        RequestedAt = command.RequestedAt;
        Address = new RentalOrderAddress(command.Street, command.City, command.PostalCode);
        Amount = command.Amount;
    }

    /// <summary>Primary key, auto-generated.</summary>
    public int RentalOrderId { get; }

    /// <summary>Customer name for the rental order.</summary>
    public string Customer { get; private set; }

    /// <summary>Vehicle type for the rental order.</summary>
    public EVehicles VehiclesId { get; private set; }

    /// <summary>Vehicle plate.</summary>
    public string Plate { get; private set; }

    /// <summary>Requested date and time for the rental.</summary>
    public DateTime RequestedAt { get; private set; }

    /// <summary>Delivery address for the rental order.</summary>
    public RentalOrderAddress Address { get; private set; }

    /// <summary>Total amount of the rental order.</summary>
    public double Amount { get; private set; }
}
