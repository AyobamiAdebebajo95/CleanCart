using FluentValidation;

namespace CleanCart.Application.Features.Auth.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress().WithMessage("A valid email is required.");

        RuleFor(x => x.Password)
            .NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters.");

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);

        RuleFor(x => x.Role)
            .Must(r => r is "Customer" or "Admin")
            .WithMessage("Role must be 'Customer' or 'Admin'.");
    }
}
