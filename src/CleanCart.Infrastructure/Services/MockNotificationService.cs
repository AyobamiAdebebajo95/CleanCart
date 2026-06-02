using CleanCart.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CleanCart.Infrastructure.Services;

/// <summary>
/// Mock notification service. Logs all notifications to ILogger (visible in console/output).
/// No external dependencies — safe for local testing.
/// </summary>
public class MockNotificationService : INotificationService
{
    private readonly ILogger<MockNotificationService> _logger;

    public MockNotificationService(ILogger<MockNotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[MockEmail] To: {To} | Subject: {Subject} | Body: {Body}",
            to, subject, body);
        return Task.CompletedTask;
    }

    public Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[MockSMS] To: {PhoneNumber} | Message: {Message}",
            phoneNumber, message);
        return Task.CompletedTask;
    }
}
