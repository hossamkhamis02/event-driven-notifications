using FluentValidation;
using Notifications.Publisher.DTOs;

namespace Notifications.Publisher.Validators;

public class PaymentFailedRequestValidator : AbstractValidator<PaymentFailedRequest>
{
    public PaymentFailedRequestValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.CustomerEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.FailureReason).NotEmpty().MaximumLength(500);
        RuleFor(x => x.AttemptedAmount).GreaterThanOrEqualTo(0);
    }
}
