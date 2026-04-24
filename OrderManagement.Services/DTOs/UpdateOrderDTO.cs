namespace OrderManagement.Services.DTOs;

/// <summary>
/// Data transfer object for updating an existing order.
/// Validated by <see cref="OrderManagement.API.Validators.UpdateOrderDTOValidator"/> before processing.
/// </summary>
public class UpdateOrderDTO
{
    /// <summary>Name of the customer placing the order.</summary>
    public required string CustomerName { get; set; }

    /// <summary>Total monetary amount of the order.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Current status: Pending, Confirmed, Shipped, Delivered, Cancelled.</summary>
    public required string Status { get; set; }

    /// <summary>Shipping address for the order.</summary>
    public string? ShippingAddress { get; set; }

    /// <summary>Additional notes or instructions.</summary>
    public string? Notes { get; set; }
}