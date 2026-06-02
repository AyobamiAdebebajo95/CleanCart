using CleanCart.Domain.Entities;
using CleanCart.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanCart.API.Controllers;

/// <summary>
/// Development-only test utilities. Disabled in Production.
/// </summary>
[ApiController]
[Route("api/test")]
[Produces("application/json")]
public class TestController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public TestController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    /// <summary>
    /// Seeds the database with sample products, a test customer, and an admin user.
    /// Only available in Development environment.
    /// </summary>
    /// <response code="200">Seed completed.</response>
    /// <response code="403">Not available in Production.</response>
    [HttpPost("seed")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Seed(CancellationToken cancellationToken)
    {
        if (!_env.IsDevelopment())
            return Forbid();

        var seeded = new List<string>();

        // Seed test customer
        const string testEmail = "customer@test.com";
        if (!await _context.Users.AnyAsync(u => u.Email == testEmail, cancellationToken))
        {
            var customer = new User(testEmail, BCrypt.Net.BCrypt.HashPassword("Test123!"), "Test", "Customer", "Customer");
            _context.Users.Add(customer);
            seeded.Add($"User: {testEmail} / Test123!");
        }

        // Seed extra products
        var extraProducts = new[]
        {
            new Product("Mechanical Keyboard", "Tactile mechanical keyboard with RGB backlight.", 129.99m, 20, "Electronics"),
            new Product("Water Bottle", "Insulated stainless steel water bottle, 32oz.", 24.99m, 200, "Sports"),
            new Product("Notebook Set", "Pack of 3 premium hardcover notebooks.", 19.99m, 150, "Office"),
        };

        foreach (var p in extraProducts)
        {
            if (!await _context.Products.AnyAsync(x => x.Name == p.Name, cancellationToken))
            {
                _context.Products.Add(p);
                seeded.Add($"Product: {p.Name}");
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            Message = "Seed completed.",
            Seeded = seeded,
            AdminCredentials = new { Email = "admin@cleancart.com", Password = "Admin123!" },
            TestUserCredentials = new { Email = testEmail, Password = "Test123!" }
        });
    }
}
