using MechanicShop.Application.Features.Identity;
using MechanicShop.Domain.Common.Results;
using MediatR;
namespace MechanicShop.Application.Features.Identity.Queries.GenerateTokens;

public record RefreshTokenQuery(string RefreshToken, string ExpiredAccessToken) : IRequest<Result<TokenResponse>>;