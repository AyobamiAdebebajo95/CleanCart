namespace CleanCart.Domain.Enums;

/// <summary>
/// Categorises in-app notifications so the client can render appropriate icons/colours.
/// </summary>
public enum NotificationType
{
    OrderPlaced = 0,
    OrderStatusChanged = 1,
    PaymentSucceeded = 2,
    PaymentFailed = 3,
    General = 4
}
