using OrderManagement.Services.DTOs;

namespace OrderManagement.Services.BusinessLogic;

/// <summary>
/// Defines business logic operations for orders.
/// Every method accepts a transactionId for end-to-end request tracing
/// and a cancellationToken for cooperative cancellation.
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// Retrieves all orders, optionally filtering by active status.
    /// </summary>
    /// <param name="onlyActive">When true, returns only active (non-deleted) orders.</param>
    /// <param name="transactionId">Unique identifier for tracing this request across layers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of order DTOs.</returns>
    Task<IEnumerable<OrderDTO>> GetAllAsync(bool onlyActive, string transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single order by its unique identifier.
    /// </summary>
    /// <param name="id">The order ID.</param>
    /// <param name="transactionId">Unique identifier for tracing this request across layers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order DTO.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when the order is not found.</exception>
    Task<OrderDTO> GetByIdAsync(Guid id, string transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="dto">The order creation data.</param>
    /// <param name="transactionId">Unique identifier for tracing this request across layers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created order DTO.</returns>
    Task<OrderDTO> CreateAsync(CreateOrderDTO dto, string transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing order.
    /// </summary>
    /// <param name="id">The order ID to update.</param>
    /// <param name="dto">The updated order data.</param>
    /// <param name="transactionId">Unique identifier for tracing this request across layers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated order DTO.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when the order is not found.</exception>
    Task<OrderDTO> UpdateAsync(Guid id, UpdateOrderDTO dto, string transactionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes an order by setting IsActive to false.
    /// </summary>
    /// <param name="id">The order ID to delete.</param>
    /// <param name="transactionId">Unique identifier for tracing this request across layers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the order was found and deactivated.</returns>
    /// <exception cref="KeyNotFoundException">Thrown when the order is not found.</exception>
    Task<bool> DeleteAsync(Guid id, string transactionId, CancellationToken cancellationToken = default);
}