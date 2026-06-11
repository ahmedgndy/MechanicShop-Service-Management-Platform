using System.Data;
using FluentValidation;

namespace MechanicShop.Application.Features.Identity.Queries.GenerateTokens;

public sealed class RefreshTokenQueryValidator : AbstractValidator<RefreshTokenQuery>
{
    public RefreshTokenQueryValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithErrorCode("RefreshToken_Required").WithMessage("Refresh token is required.");
        RuleFor(x => x.ExpiredAccessToken).NotEmpty().WithErrorCode("ExpiredAccessToken_Required").WithMessage("Expired access token is required.");
    }
}