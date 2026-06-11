

using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Features.Identity.Queries.GenerateTokens;

public sealed class GenerateTokenQueryHandler(ILogger logger, IIdentityService identityService, ITokenProvider tokenProvider) : IRequestHandler<GenerateTokenQuery, Result<TokenResponse>>
{
    private readonly ILogger _logger = logger;
    private readonly ITokenProvider _tokenProvider = tokenProvider;

    private readonly IIdentityService _identityService = identityService;

    public async Task<Result<TokenResponse>> Handle(GenerateTokenQuery query, CancellationToken cancellationToken)
    {
        var userResponse = await _identityService.AuthenticateAsync(query.Email, query.Password);
        if (userResponse.IsError)
        {
            return userResponse.Errors;

        }

        var generateTokenResult = await _tokenProvider.GenerateJwtTokenAsync(userResponse.Value, cancellationToken);
        if (generateTokenResult.IsError)
        {
            _logger.LogError("Generate token error occurred: {ErrorDescription}", generateTokenResult.TopError.Description);

            return generateTokenResult.Errors;
        }

        return generateTokenResult.Value;

    }
}
