using FluentValidation;
using OrderManagement.Services.DTOs;

namespace OrderManagement.API.Validators;

/// <summary>
/// Validates the update order request body.
/// Rules: CustomerName required (max 100), TotalAmount >= 0, Status must be a valid value.
/// ShippingAddress and Notes validated only when provided.
/// </summary>
public class UpdateOrderDTOValidator : AbstractValidator<UpdateOrderDTO>
{
    private static readonly string[] ValidStatuses =
        { "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled" };

    /// <summary>
    /// Initializes validation rules for <see cref="UpdateOrderDTO"/>.
    /// </summary>
    public UpdateOrderDTOValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Customer name is required.")
            .MaximumLength(100)
            .WithMessage("Customer name must not exceed 100 characters.");

        RuleFor(x => x.TotalAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Total amount must be greater than or equal to zero.");

        RuleFor(x => x.Status)
            .NotEmpty()
            .WithMessage("Status is required.")
            .Must(status => ValidStatuses.Contains(status))
            .WithMessage("Status must be one of: Pending, Confirmed, Shipped, Delivered, Cancelled.");

        When(x => !string.IsNullOrEmpty(x.ShippingAddress), () =>
        {
            RuleFor(x => x.ShippingAddress)
                .MaximumLength(250)
                .WithMessage("Shipping address must not exceed 250 characters.");
        });

        When(x => !string.IsNullOrEmpty(x.Notes), () =>
        {
            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Notes must not exceed 500 characters.");
        });
    }
}