using ASP_NET_23._TaskFlow_CQRS.Application.DTOs;
using FluentValidation;

namespace ASP_NET_23._TaskFlow_CQRS.Application.Features.Auth;

class LoginCommandValidator : AbstractValidator<RegisterRequestDto>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
    .NotEmpty().WithMessage("Email is required")
    .EmailAddress().WithMessage("Email is not valid");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long")
            .Password();
    }
}
