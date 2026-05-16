namespace Notifications.Publisher.DTOs;

public class UserRegisteredRequest
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public string VerificationToken { get; set; } = string.Empty;
}
