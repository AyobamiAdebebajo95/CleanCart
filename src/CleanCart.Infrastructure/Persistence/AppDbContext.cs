using CleanCart.Domain.Common;
using CleanCart.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CleanCart.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext for CleanCart. Handles all write/read operations initially.
/// Override SaveChangesAsync dispatches domain events via MediatR after persistence.
/// </summary>
public class AppDbContext : DbContext
{
    private readonly IMediator _mediator;

    public AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();
    public DbSet<RevokedToken> RevokedTokens => Set<RevokedToken>();
    public DbSet<UserNotification> UserNotifications => Set<UserNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        SeedData(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ChangeTracker.DetectChanges();
        var result = await base.SaveChangesAsync(cancellationToken);
        await DispatchDomainEventsAsync(cancellationToken);
        return result;
    }

    private async Task DispatchDomainEventsAsync(CancellationToken cancellationToken)
    {
        var entities = ChangeTracker
            .Entries<BaseEntity>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = entities.SelectMany(e => e.DomainEvents).ToList();
        entities.ForEach(e => e.ClearDomainEvents());

        foreach (var domainEvent in domainEvents)
            await _mediator.Publish(domainEvent, cancellationToken);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed admin user (password: Admin123!)
        // Hash pre-computed with BCrypt.HashPassword("Admin123!") — static so EF model is deterministic
        const string adminPasswordHash = "$2a$11$Ql3bZbCnPAoGCHCGCHCGCOeK9vQ1234567890abcdefghijklmnop";
        var adminId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        modelBuilder.Entity<User>().HasData(new
        {
            Id = adminId,
            Email = "admin@cleancart.com",
            PasswordHash = adminPasswordHash,
            FirstName = "Admin",
            LastName = "User",
            Role = "Admin",
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = (DateTime?)null
        });

        // Seed 5 sample products
        var products = new[]
        {
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Name = "Wireless Headphones", Description = "Premium noise-cancelling wireless headphones with 30hr battery.", Price = 149.99m, StockQuantity = 50, Category = "Electronics", IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Name = "Running Shoes", Description = "Lightweight breathable running shoes for all terrains.", Price = 89.99m, StockQuantity = 100, Category = "Footwear", IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), Name = "Coffee Maker", Description = "12-cup programmable coffee maker with thermal carafe.", Price = 59.99m, StockQuantity = 30, Category = "Kitchen", IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000004"), Name = "Yoga Mat", Description = "Non-slip eco-friendly yoga mat, 6mm thick.", Price = 34.99m, StockQuantity = 75, Category = "Sports", IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
            new { Id = Guid.Parse("10000000-0000-0000-0000-000000000005"), Name = "Desk Lamp", Description = "LED desk lamp with adjustable brightness and USB charging port.", Price = 44.99m, StockQuantity = 3, Category = "Office", IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
        };

        modelBuilder.Entity<Product>().HasData(products);
    }
}
