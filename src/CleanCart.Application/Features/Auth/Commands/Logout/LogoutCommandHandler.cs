using CleanCart.Domain.Interfaces;
using MediatR;

namespace CleanCart.Application.Features.Auth.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand>
{
    private readonly ITokenRevocationRepository _revocationRepo;

    public LogoutCommandHandler(ITokenRevocationRepository revocationRepo)
    {
        _revocationRepo = revocationRepo;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await _revocationRepo.RevokeAsync(
            request.Jti,
            request.UserId,
            request.TokenExpiresAt,
            cancellationToken);
    }
}
