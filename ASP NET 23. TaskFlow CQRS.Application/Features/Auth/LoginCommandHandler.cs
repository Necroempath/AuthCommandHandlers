using ASP_NET_23._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_23._TaskFlow_CQRS.Application.Interfaces;
using MediatR;

namespace ASP_NET_23._TaskFlow_CQRS.Application.Features.Auth;

class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IAuthUserStore _authUserStore;
    private readonly TokenGenerator _tokenGenerator;

    public LoginCommandHandler(IAuthUserStore authUserStore, TokenGenerator tokenGenerator)
    {
        _authUserStore = authUserStore;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var userId = await _authUserStore.FindUserIdByEmailOrIdAsync(request.LoginRequestDto.Email);
        if (userId is null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!await _authUserStore.CheckPasswordAsync(userId, request.LoginRequestDto.Password))
            throw new UnauthorizedAccessException("Invalid email or password.");

        return await _tokenGenerator.GenerateTokensAsync(userId, request.LoginRequestDto.Email);
    }
}
