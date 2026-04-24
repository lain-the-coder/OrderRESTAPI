namespace OrderManagement.Services.DTOs;

/// <summary>
/// Data transfer object representing an order returned to the client.
/// </summary>
public class OrderDTO
{
    /// <summary>Unique identifier for the order.</summary>
    public Guid OrderId { get; set; }

    /// <summary>Name of the customer who placed the order.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Date and time the order was placed.</summary>
    public DateTime OrderDate { get; set; }

    /// <summary>Total monetary amount of the order.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Current status: Pending, Confirmed, Shipped, Delivered, Cancelled.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Shipping address for the order.</summary>
    public string? ShippingAddress { get; set; }

    /// <summary>Additional notes or instructions.</summary>
    public string? Notes { get; set; }

    /// <summary>Whether the order is active (not soft-deleted).</summary>
    public bool IsActive { get; set; }

    /// <summary>Timestamp when the order was created.</summary>
    public DateTime CreatedDate { get; set; }

    /// <summary>Timestamp when the order was last updated.</summary>
    public DateTime? UpdatedDate { get; set; }
}