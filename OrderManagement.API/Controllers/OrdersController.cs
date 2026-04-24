using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.Models.Responses;
using OrderManagement.Services.BusinessLogic;
using OrderManagement.Services.DTOs;

namespace OrderManagement.API.Controllers;

/// <summary>
/// API controller for order operations.
/// Orchestration only — no business logic. Validates input, calls service, maps exceptions.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
[AllowAnonymous] // Remove this line when authentication is enforced
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IValidator<CreateOrderDTO> _createValidator;
    private readonly IValidator<UpdateOrderDTO> _updateValidator;
    private readonly ILogger<OrdersController> _logger;

    /// <summary>
    /// Initializes a new instance of <see cref="OrdersController"/>.
    /// </summary>
    public OrdersController(
        IOrderService orderService,
        IValidator<CreateOrderDTO> createValidator,
        IValidator<UpdateOrderDTO> updateValidator,
        ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all orders, optionally filtering by active status.
    /// </summary>
    /// <param name="onlyActive">When true, returns only active orders. Defaults to true.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A list of orders or a standardized error response.</returns>
    /// <response code="200">Orders retrieved successfully.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(
        [FromQuery] bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var transactionId = $"{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..32];
        _logger.LogInformation(
            "********************************************\n" +
            "OrdersController :: GetAll :: Request received\n" +
            "OnlyActive: {OnlyActive}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            onlyActive, transactionId);

        try
        {
            var orders = await _orderService.GetAllAsync(onlyActive, transactionId, cancellationToken);

            _logger.LogInformation(
                "********************************************\n" +
                "OrdersController :: GetAll :: SUCCESS :: Returning response\n" +
                "Count: {Count}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                orders.Count(), transactionId);

            return Ok(orders);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: GetAll :: FAILED :: Request timed out\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                transactionId);
            return StatusCode(504, new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "TIMEOUT_ERROR", Code = "9999998", Message = "The database request timed out." }
                }
            });
        }
    }

    /// <summary>
    /// Retrieves a single order by its unique identifier.
    /// </summary>
    /// <param name="id">The order ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The order or a standardized error response.</returns>
    /// <response code="200">Order retrieved successfully.</response>
    /// <response code="404">Order not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var transactionId = $"{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..32];
        _logger.LogInformation(
            "********************************************\n" +
            "OrdersController :: GetById :: Request received\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        try
        {
            var order = await _orderService.GetByIdAsync(id, transactionId, cancellationToken);

            _logger.LogInformation(
                "********************************************\n" +
                "OrdersController :: GetById :: SUCCESS :: Returning response\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);

            return Ok(order);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: GetById :: FAILED :: Order not found\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);
            return NotFound(new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "NOT_FOUND_ERROR", Code = "1900001", Message = ex.Message }
                }
            });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: GetById :: FAILED :: Request timed out\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                transactionId);
            return StatusCode(504, new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "TIMEOUT_ERROR", Code = "9999998", Message = "The database request timed out." }
                }
            });
        }
    }

    /// <summary>
    /// Creates a new order.
    /// </summary>
    /// <param name="dto">The order creation data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created order or a standardized error response.</returns>
    /// <response code="201">Order created successfully.</response>
    /// <response code="400">Validation error.</response>
    /// <response code="500">Internal server error.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderDTO dto,
        CancellationToken cancellationToken = default)
    {
        var transactionId = $"{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..32];
        _logger.LogInformation(
            "********************************************\n" +
            "OrdersController :: Create :: Request received\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            transactionId);

        // Validate request body
        var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorResponse = new ErrorResponse
            {
                Errors = validationResult.Errors.Select(e => new ErrorDetail
                {
                    Type = "VALIDATION_ERROR",
                    Code = "1900004",
                    Message = e.ErrorMessage
                }).ToList()
            };

            _logger.LogWarning(
                "********************************************\n" +
                "OrdersController :: Create :: FAILED :: Validation error\n" +
                "Errors: {Errors}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage)),
                transactionId);

            return BadRequest(errorResponse);
        }

        try
        {
            var createdOrder = await _orderService.CreateAsync(dto, transactionId, cancellationToken);

            _logger.LogInformation(
                "********************************************\n" +
                "OrdersController :: Create :: SUCCESS :: Returning response\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                createdOrder.OrderId, transactionId);

            return CreatedAtAction(nameof(GetById), new { id = createdOrder.OrderId }, createdOrder);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: Create :: FAILED :: Business rule violation\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                transactionId);
            return Conflict(new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "CONFLICT_ERROR", Code = "1900002", Message = ex.Message }
                }
            });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: Create :: FAILED :: Request timed out\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                transactionId);
            return StatusCode(504, new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "TIMEOUT_ERROR", Code = "9999998", Message = "The database request timed out." }
                }
            });
        }
    }

    /// <summary>
    /// Updates an existing order.
    /// </summary>
    /// <param name="id">The order ID to update.</param>
    /// <param name="dto">The updated order data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated order or a standardized error response.</returns>
    /// <response code="200">Order updated successfully.</response>
    /// <response code="400">Validation error.</response>
    /// <response code="404">Order not found.</response>
    /// <response code="409">Business rule conflict.</response>
    /// <response code="500">Internal server error.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(OrderDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateOrderDTO dto,
        CancellationToken cancellationToken = default)
    {
        var transactionId = $"{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..32];
        _logger.LogInformation(
            "********************************************\n" +
            "OrdersController :: Update :: Request received\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        // Validate request body
        var validationResult = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errorResponse = new ErrorResponse
            {
                Errors = validationResult.Errors.Select(e => new ErrorDetail
                {
                    Type = "VALIDATION_ERROR",
                    Code = "1900004",
                    Message = e.ErrorMessage
                }).ToList()
            };

            _logger.LogWarning(
                "********************************************\n" +
                "OrdersController :: Update :: FAILED :: Validation error\n" +
                "Errors: {Errors}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage)),
                transactionId);

            return BadRequest(errorResponse);
        }

        try
        {
            var updatedOrder = await _orderService.UpdateAsync(id, dto, transactionId, cancellationToken);

            _logger.LogInformation(
                "********************************************\n" +
                "OrdersController :: Update :: SUCCESS :: Returning response\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);

            return Ok(updatedOrder);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: Update :: FAILED :: Order not found\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);
            return NotFound(new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "NOT_FOUND_ERROR", Code = "1900001", Message = ex.Message }
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: Update :: FAILED :: Business rule violation\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);
            return Conflict(new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "CONFLICT_ERROR", Code = "1900002", Message = ex.Message }
                }
            });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: Update :: FAILED :: Request timed out\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                transactionId);
            return StatusCode(504, new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "TIMEOUT_ERROR", Code = "9999998", Message = "The database request timed out." }
                }
            });
        }
    }

    /// <summary>
    /// Soft-deletes an order by setting IsActive to false.
    /// </summary>
    /// <param name="id">The order ID to delete.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content on success or a standardized error response.</returns>
    /// <response code="204">Order deleted successfully.</response>
    /// <response code="404">Order not found.</response>
    /// <response code="500">Internal server error.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        var transactionId = $"{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..32];
        _logger.LogInformation(
            "********************************************\n" +
            "OrdersController :: Delete :: Request received\n" +
            "OrderId: {OrderId}\n" +
            "TransactionId: {TransactionId}\n" +
            "********************************************",
            id, transactionId);

        try
        {
            await _orderService.DeleteAsync(id, transactionId, cancellationToken);

            _logger.LogInformation(
                "********************************************\n" +
                "OrdersController :: Delete :: SUCCESS :: Order deactivated\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: Delete :: FAILED :: Order not found\n" +
                "OrderId: {OrderId}\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                id, transactionId);
            return NotFound(new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "NOT_FOUND_ERROR", Code = "1900001", Message = ex.Message }
                }
            });
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex,
                "********************************************\n" +
                "OrdersController :: Delete :: FAILED :: Request timed out\n" +
                "TransactionId: {TransactionId}\n" +
                "********************************************",
                transactionId);
            return StatusCode(504, new ErrorResponse
            {
                Errors = new List<ErrorDetail>
                {
                    new() { Type = "TIMEOUT_ERROR", Code = "9999998", Message = "The database request timed out." }
                }
            });
        }
    }
}