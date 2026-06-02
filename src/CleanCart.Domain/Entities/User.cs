using CleanCart.Domain.Common;

namespace CleanCart.Domain.Entities;

/// <summary>
/// Represents a registered user of the CleanCart platform.
/// </summary>
public class User : BaseEntity, IAuditableEntity
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Role { get; private set; } = "Customer";

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // EF Core constructor
    private User() { }

    public User(string email, string passwordHash, string firstName, string lastName, string role = "Customer")
    {
        Email = email.ToLowerInvariant();
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }
}
