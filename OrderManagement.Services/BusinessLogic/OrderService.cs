using AutoMapper;
using Microsoft.Extensions.Logging;
using OrderManagement.Repository.Models.Domain;
using OrderManagement.Repository.Services;
using OrderManagement.Services.DTOs;

namespace OrderManagement.Services.BusinessLogic;

/// <summary>
/// Implements business logic operations for orders.
/// Logs operations with TransactionId for end-to-end tracing.
/// Errors are logged WITHOUT stack traces — the controller layer provides full stack traces.
/// </summary>
public class OrderService : IOrderService
{
    private readonly IOrderRepo _orderRepo;
    private readonly IMapper _mapper;
    private readonly ILogger<OrderService> _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="OrderService"/>.
    /// </summary>
    public OrderService(IOrderRepo orderRepo, IMapper mapper, ILogger<OrderService> logger)
    {
        _orderRepo = orderRepo;
        _mapper = mapper;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<OrderDTO>> GetAllAsync(bool onlyActive, string transactionId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: GetAllAsync :: Retrieving orders\n" +
            "OnlyActive: {OnlyActive}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            onlyActive, transactionId);

        var orders = await _orderRepo.GetAllAsync(onlyActive, transactionId, cancellationToken);
        var orderDtos = _mapper.Map<IEnumerable<OrderDTO>>(orders);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: GetAllAsync :: SUCCESS\n" +
            "Count: {Count}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            orderDtos.Count(), transactionId);

        return orderDtos;
    }

    /// <inheritdoc />
    public async Task<OrderDTO> GetByIdAsync(Guid id, string transactionId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: GetByIdAsync :: Retrieving order\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        var order = await _orderRepo.GetByIdAsync(id, transactionId, cancellationToken);

        if (order == null)
        {
            _logger.LogError(
                "********************************************\n" +
                "OrderService :: GetByIdAsync :: FAILED :: Order not found\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);

            throw new KeyNotFoundException($"Order with ID '{id}' was not found.");
        }

        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: GetByIdAsync :: SUCCESS\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        return _mapper.Map<OrderDTO>(order);
    }

    /// <inheritdoc />
    public async Task<OrderDTO> CreateAsync(CreateOrderDTO dto, string transactionId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: CreateAsync :: Creating order\n" +
            "CustomerName: {CustomerName} | TotalAmount: {TotalAmount}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            dto.CustomerName, dto.TotalAmount, transactionId);

        var order = _mapper.Map<Order>(dto);
        order.OrderId = Guid.NewGuid();
        order.OrderDate = DateTime.UtcNow;
        order.Status = "Pending";
        order.IsActive = true;
        order.CreatedDate = DateTime.UtcNow;

        var createdOrder = await _orderRepo.CreateAsync(order, transactionId, cancellationToken);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: CreateAsync :: SUCCESS\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            createdOrder.OrderId, transactionId);

        return _mapper.Map<OrderDTO>(createdOrder);
    }

    /// <inheritdoc />
    public async Task<OrderDTO> UpdateAsync(Guid id, UpdateOrderDTO dto, string transactionId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: UpdateAsync :: Updating order\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        var existingOrder = await _orderRepo.GetByIdAsync(id, transactionId, cancellationToken);

        if (existingOrder == null)
        {
            _logger.LogError(
                "********************************************\n" +
                "OrderService :: UpdateAsync :: FAILED :: Order not found\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);

            throw new KeyNotFoundException($"Order with ID '{id}' was not found.");
        }

        _mapper.Map(dto, existingOrder);
        existingOrder.OrderId = id;
        existingOrder.UpdatedDate = DateTime.UtcNow;

        var updatedOrder = await _orderRepo.UpdateAsync(existingOrder, transactionId, cancellationToken);

        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: UpdateAsync :: SUCCESS\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        return _mapper.Map<OrderDTO>(updatedOrder);
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, string transactionId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: DeleteAsync :: Deleting order\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        var result = await _orderRepo.DeleteAsync(id, transactionId, cancellationToken);

        if (!result)
        {
            _logger.LogError(
                "********************************************\n" +
                "OrderService :: DeleteAsync :: FAILED :: Order not found\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);

            throw new KeyNotFoundException($"Order with ID '{id}' was not found.");
        }

        _logger.LogInformation(
            "********************************************\n" +
            "OrderService :: DeleteAsync :: SUCCESS\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        return true;
    }
}