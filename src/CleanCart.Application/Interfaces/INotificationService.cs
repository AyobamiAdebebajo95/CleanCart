namespace CleanCart.Application.Interfaces;

/// <summary>
/// Abstraction for sending notifications. Implemented by a mock in Infrastructure.
/// </summary>
public interface INotificationService
{
    Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
    Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}
