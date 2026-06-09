
using MechanicShop.Application.Common.Interfaces;
using MechanicShop.Domain.Common.Results;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace MechanicShop.Application.Common.Behaviors;


public class CacheBehavior<TRequest, TResponse>(HybridCache hybridCache,
                                                ILogger<CacheBehavior<TRequest, TResponse>> logger)
                                                : IPipelineBehavior<TRequest, TResponse>
                                                where TRequest : notnull

{
    private readonly HybridCache _hybridCache = hybridCache;
    private readonly ILogger<CacheBehavior<TRequest, TResponse>> _logger = logger;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (request is not ICachedQuery cachedRequest)
        {
            return await next();
        }

        _logger.LogInformation("Handling cached query: {QueryType} ", typeof(TRequest).Name);


        var result = await _hybridCache.GetOrCreateAsync<TResponse>(
            cachedRequest.CacheKey,
             _ => new ValueTask<TResponse>((TResponse)(Object)null!), //handle cache miss by returning default value, actual handler will be executed to populate cache
            new HybridCacheEntryOptions
            {
                Flags = HybridCacheEntryFlags.DisableUnderlyingData //don't cache if the cache is missing 
            }
        );


        if (result is null)
        {

            result = await next(); // Execute handler if not in cache
            if (result is IResult res && res.IsSuccess)
            {
                _logger.LogInformation("Caching result for query: {QueryType} ", typeof(TRequest).Name);

                await _hybridCache.SetAsync(
                    cachedRequest.CacheKey,
                    result,
                    new HybridCacheEntryOptions
                    {
                        Expiration = cachedRequest.Expiration,

                    },
                    cachedRequest.Tags,

                    cancellationToken: ct);

            }
        }



        return result;
    }
}
