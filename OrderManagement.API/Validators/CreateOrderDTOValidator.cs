using FluentValidation;
using OrderManagement.Services.DTOs;

namespace OrderManagement.API.Validators;

/// <summary>
/// Validates the create order request body.
/// Rules: CustomerName is required (max 100), TotalAmount must be >= 0.
/// ShippingAddress and Notes validated only when provided.
/// </summary>
public class CreateOrderDTOValidator : AbstractValidator<CreateOrderDTO>
{
    /// <summary>
    /// Initializes validation rules for <see cref="CreateOrderDTO"/>.
    /// </summary>
    public CreateOrderDTOValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Customer name is required.")
            .MaximumLength(100)
            .WithMessage("Customer name must not exceed 100 characters.");

        RuleFor(x => x.TotalAmount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Total amount must be greater than or equal to zero.");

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