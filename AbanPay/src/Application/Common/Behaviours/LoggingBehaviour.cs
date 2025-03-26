using MediatR.Pipeline;
using Microsoft.Extensions.Logging;

namespace AbanPay.Application.Common.Behaviours;

public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger _logger;

    public LoggingBehaviour(ILogger<TRequest> logger)
    {
        _logger = logger;
    }


    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("AbanPay Request: {Name} {@Request}",
            requestName, request);

        var response = await next();

        _logger.LogInformation("AbanPay Response For Request {Name} {@Request}: {@Response}", requestName, request,
            response);

        return response;
    }
}
