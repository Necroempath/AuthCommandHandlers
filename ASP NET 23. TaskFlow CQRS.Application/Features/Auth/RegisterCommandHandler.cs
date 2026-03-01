using ASP_NET_23._TaskFlow_CQRS.Application.DTOs;
using ASP_NET_23._TaskFlow_CQRS.Application.Interfaces;
using MediatR;

namespace ASP_NET_23._TaskFlow_CQRS.Application.Features.Auth;

class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IAuthUserStore _authUserStore;
    private readonly TokenGenerator _tokenGenerator;

    public RegisterCommandHandler(IAuthUserStore authUserStore, TokenGenerator tokenGenerator)
    {
        _authUserStore = authUserStore;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _authUserStore.FindUserIdByEmailOrIdAsync(request.RegisterRequestDto.Email) is not null)
            throw new InvalidOperationException("User with this email already exists.");

        var userId = await _authUserStore.CreateUserAsync(request.RegisterRequestDto);
        await _authUserStore.AddToRoleAsync(userId, "User");

        return await _tokenGenerator.GenerateTokensAsync(userId, request.RegisterRequestDto.Email);
    }
}
