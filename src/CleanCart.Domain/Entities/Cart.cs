using CleanCart.Domain.Common;

namespace CleanCart.Domain.Entities;

/// <summary>
/// Represents a user's shopping cart. Persisted to SQL so it survives API restarts.
/// </summary>
public class Cart : BaseEntity
{
    public Guid UserId { get; private set; }

    private readonly List<CartItem> _items = [];
    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

    // EF Core constructor
    private Cart() { }

    public Cart(Guid userId)
    {
        UserId = userId;
    }

    /// <summary>
    /// Adds a product to the cart. Returns the new CartItem if created, or null if quantity was increased on an existing item.
    /// </summary>
    public CartItem? AddItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        var existing = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is not null)
        {
            existing.IncreaseQuantity(quantity);
            return null; // existing item updated, no new entity
        }

        var newItem = new CartItem(Id, productId, productName, unitPrice, quantity);
        _items.Add(newItem);
        return newItem; // new entity that needs to be explicitly added to DbContext
    }

    /// <summary>
    /// Removes an item from the cart. Returns the removed CartItem for explicit DbContext removal.
    /// </summary>
    public CartItem RemoveItem(Guid cartItemId)
    {
        var item = _items.FirstOrDefault(i => i.Id == cartItemId)
            ?? throw new KeyNotFoundException($"Cart item '{cartItemId}' not found.");
        _items.Remove(item);
        return item;
    }

    public void UpdateItemQuantity(Guid cartItemId, int newQuantity)
    {
        var item = _items.FirstOrDefault(i => i.Id == cartItemId)
            ?? throw new KeyNotFoundException($"Cart item '{cartItemId}' not found.");
        item.SetQuantity(newQuantity);
    }

    /// <summary>
    /// Clears all items from the cart. Returns the removed items for explicit DbContext removal.
    /// </summary>
    public IReadOnlyList<CartItem> Clear()
    {
        var removed = _items.ToList();
        _items.Clear();
        return removed;
    }

    public decimal TotalAmount => _items.Sum(i => i.UnitPrice * i.Quantity);
}
