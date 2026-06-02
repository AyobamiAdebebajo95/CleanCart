using CleanCart.Domain.Entities;
using CleanCart.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanCart.Infrastructure.Persistence.Repositories;

public class UserNotificationRepository : IUserNotificationRepository
{
    private readonly AppDbContext _context;

    public UserNotificationRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(UserNotification notification, CancellationToken cancellationToken = default)
        => await _context.UserNotifications.AddAsync(notification, cancellationToken);

    public async Task<IEnumerable<UserNotification>> GetByUserIdAsync(
        Guid userId, int page, int pageSize, CancellationToken cancellationToken = default)
        => await _context.UserNotifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<UserNotification?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.UserNotifications.FindAsync([id], cancellationToken);

    public Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
        => _context.UserNotifications
            .CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);

    public async Task MarkAllReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var unread = await _context.UserNotifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var n in unread)
            n.MarkAsRead();

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task PurgeOldAsync(int olderThanDays, CancellationToken cancellationToken = default)
    {
        var cutoff = DateTime.UtcNow.AddDays(-olderThanDays);
        var old = await _context.UserNotifications
            .Where(n => n.CreatedAt < cutoff)
            .ToListAsync(cancellationToken);

        if (old.Count > 0)
        {
            _context.UserNotifications.RemoveRange(old);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public Task SaveAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
