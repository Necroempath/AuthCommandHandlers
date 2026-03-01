using ASP_NET_23._TaskFlow_CQRS.Application.DTOs;
using FluentValidation;

namespace ASP_NET_23._TaskFlow_CQRS.Application.Features.Auth;

class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh Token is required");
    }
}
