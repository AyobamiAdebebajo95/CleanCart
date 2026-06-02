using CleanCart.Domain.Common;
using CleanCart.Domain.Enums;

namespace CleanCart.Domain.Entities;

/// <summary>
/// Represents a customer order with full lifecycle tracking.
/// </summary>
public class Order : BaseEntity, IAuditableEntity
{
    public string OrderNumber { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public string CustomerEmail { get; private set; } = string.Empty;
    public string ShippingAddress { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    private readonly List<OrderItem> _items = [];
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private readonly List<OrderStatusHistory> _statusHistory = [];
    public IReadOnlyCollection<OrderStatusHistory> StatusHistory => _statusHistory.AsReadOnly();

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // EF Core constructor
    private Order() { }

    public Order(Guid userId, string customerEmail, string shippingAddress)
    {
        UserId = userId;
        CustomerEmail = customerEmail;
        ShippingAddress = shippingAddress;
        Status = OrderStatus.Pending;
        OrderNumber = GenerateOrderNumber();
        CreatedAt = DateTime.UtcNow;
        _statusHistory.Add(new OrderStatusHistory(Id, OrderStatus.Pending, "Order placed"));
    }

    public void AddItem(Product product, int quantity)
    {
        _items.Add(new OrderItem(Id, product.Id, product.Name, product.Price, quantity));
        RecalculateTotal();
    }

    public OrderStatusHistory UpdateStatus(OrderStatus newStatus, string? note = null)
    {
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
        var history = new OrderStatusHistory(Id, newStatus, note);
        _statusHistory.Add(history);
        return history;
    }

    private void RecalculateTotal() =>
        TotalAmount = _items.Sum(i => i.UnitPrice * i.Quantity);

    private static string GenerateOrderNumber() =>
        $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
}
