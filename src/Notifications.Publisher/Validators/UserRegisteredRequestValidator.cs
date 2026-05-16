using FluentValidation;
using Notifications.Publisher.DTOs;

namespace Notifications.Publisher.Validators;

public class UserRegisteredRequestValidator : AbstractValidator<UserRegisteredRequest>
{
    public UserRegisteredRequestValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.VerificationToken).NotEmpty();
    }
}
