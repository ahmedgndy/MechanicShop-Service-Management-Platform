using MechanicShop.Application.Common.Interfaces;
using MediatR;
using MediatR.Pipeline;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Common.Behaviors;

public class LoggingBehaviour<TRequest>(ILogger<TRequest> logger, IUser user, IIdentityService identityService) : IRequestPreProcessor<TRequest>
{
    private readonly ILogger<TRequest> _logger = logger;
    private readonly IIdentityService _identityService = identityService;

    private readonly IUser _user = user;


    public async Task Process(TRequest request, CancellationToken ct)
    {
        var requestName = typeof(TRequest).Name;
        var userId = _user.Id ?? "Anonymous";

        string? userName = string.Empty;

        if (!string.IsNullOrEmpty(userId))
        {
            userName = await _identityService.GetUserNameAsync(userId);
        }

        _logger.LogInformation(
           "Request: {Name} {@UserId} {@UserName} {@Request}", requestName, userId, userName, request);
    }

}

