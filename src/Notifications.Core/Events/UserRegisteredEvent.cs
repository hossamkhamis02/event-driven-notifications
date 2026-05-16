namespace Notifications.Core.Events;

public record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string FullName,
    DateTime RegistrationDate,
    string VerificationToken
);
