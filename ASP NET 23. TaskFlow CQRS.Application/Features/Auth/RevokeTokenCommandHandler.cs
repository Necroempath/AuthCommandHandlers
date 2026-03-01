using ASP_NET_23._TaskFlow_CQRS.Application.Interfaces;
using MediatR;

namespace ASP_NET_23._TaskFlow_CQRS.Application.Features.Auth;

class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand>
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public RevokeTokenCommandHandler(IAuthUserStore authUserStore, IJwtTokenService jwtTokenService, IRefreshTokenRepository refreshTokenRepository, TokenGenerator tokenGenerator)
    {
        _jwtTokenService = jwtTokenService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
    {
        string jti;
        try
        {
            (_, jti) = _jwtTokenService.ValidateRefreshTokenAndGetJti(request.RefreshTokenRequest.RefreshToken, validateLifetime: false);
        }
        catch
        {
            return;
        }

        var storedToken = await _refreshTokenRepository.GetByJwtIdAsync(jti);
        if (storedToken is null || !storedToken.IsActive) return;

        storedToken.RevokedAt = DateTime.UtcNow;
        await _refreshTokenRepository.UpdateAsync(storedToken);
    }
}
