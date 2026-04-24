using OrderManagement.Repository.Models.Domain;

namespace OrderManagement.Repository.Services;

/// <summary>
/// Defines data access operations for orders.
/// </summary>
public interface IOrderRepo
{
    /// <summary>
    /// Retrieves all orders, optionally filtering by active status.
    /// </summary>
    /// <param name="onlyActive">When true, returns only active (non-deleted) orders.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of orders.</returns>
    Task<IEnumerable<Order>> GetAllAsync(bool onlyActive = true, string transactionId = "", CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single order by its unique identifier.
    /// </summary>
    /// <param name="id">The order ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order if found; otherwise null.</returns>
    Task<Order?> GetByIdAsync(Guid id, string transactionId = "", CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new order in the database.
    /// </summary>
    /// <param name="order">The order entity to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created order with database-generated values.</returns>
    Task<Order> CreateAsync(Order order, string transactionId = "", CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing order in the database.
    /// </summary>
    /// <param name="order">The order entity with updated values.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated order.</returns>
    Task<Order> UpdateAsync(Order order, string transactionId = "", CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft-deletes an order by setting IsActive to false.
    /// </summary>
    /// <param name="id">The order ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the order was found and deactivated; false otherwise.</returns>
    Task<bool> DeleteAsync(Guid id, string transactionId = "", CancellationToken cancellationToken = default);
}