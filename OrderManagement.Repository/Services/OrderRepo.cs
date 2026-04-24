using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderManagement.Repository.Data;
using OrderManagement.Repository.Models.Domain;

namespace OrderManagement.Repository.Services;

/// <summary>
/// Implements data access operations for orders using Entity Framework Core.
/// Logs operations without stack traces — controller layer handles full stack traces.
/// </summary>
public class OrderRepo : IOrderRepo
{
    private readonly AppDbContext _context;
    private readonly ILogger<OrderRepo> _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="OrderRepo"/>.
    /// </summary>
    public OrderRepo(AppDbContext context, ILogger<OrderRepo> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Order>> GetAllAsync(bool onlyActive = true, string transactionId = "", CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: GetAllAsync :: Querying orders\n" +
            "OnlyActive: {OnlyActive}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            onlyActive, transactionId);

        var query = _context.Orders.AsQueryable();

        if (onlyActive)
        {
            query = query.Where(o => o.IsActive);
        }

        var orders = await query.OrderByDescending(o => o.CreatedDate).ToListAsync(cancellationToken);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: GetAllAsync :: SUCCESS\n" +
            "Count: {Count}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            orders.Count, transactionId);

        return orders;
    }

    /// <inheritdoc />
    public async Task<Order?> GetByIdAsync(Guid id, string transactionId = "", CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: GetByIdAsync :: Querying order\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id, cancellationToken);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: GetByIdAsync :: {StatusLabel}\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            order != null ? "SUCCESS :: Order found" : "NOT FOUND",
            id, transactionId);

        return order;
    }

    /// <inheritdoc />
    public async Task<Order> CreateAsync(Order order, string transactionId = "", CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: CreateAsync :: Inserting order\n" +
            "OrderId: {OrderId} | CustomerName: {CustomerName}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            order.OrderId, order.CustomerName, transactionId);

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: CreateAsync :: SUCCESS\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            order.OrderId, transactionId);

        return order;
    }

    /// <inheritdoc />
    public async Task<Order> UpdateAsync(Order order, string transactionId = "", CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: UpdateAsync :: Updating order\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            order.OrderId, transactionId);

        _context.Orders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: UpdateAsync :: SUCCESS\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            order.OrderId, transactionId);

        return order;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, string transactionId = "", CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: DeleteAsync :: Soft-deleting order\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == id, cancellationToken);

        if (order == null)
        {
            _logger.LogInformation(
                "********************************************\n" +
                "OrderRepo :: DeleteAsync :: NOT FOUND\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);
            return false;
        }

        order.IsActive = false;
        order.UpdatedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderRepo :: DeleteAsync :: SUCCESS\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        return true;
    }
}