namespace CleanCart.Application.DTOs;

/// <summary>DTO returned after successful registration or profile fetch.</summary>
public record UserDto(Guid Id, string Email, string FirstName, string LastName, string Role);

/// <summary>DTO returned after successful login.</summary>
public record AuthTokenDto(string Token, string Email, string Role, DateTime ExpiresAt);
