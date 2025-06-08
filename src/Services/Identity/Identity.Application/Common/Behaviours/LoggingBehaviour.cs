using MediatR;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Identity.Application.Common.Behaviours;

/// <summary>
/// Logging behavior for MediatR requests
/// </summary>
/// <typeparam name="TRequest"></typeparam>
/// <typeparam name="TResponse"></typeparam>
public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
	where TRequest : notnull
{
	private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;

	public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger)
	{
		_logger = logger;
	}

	public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
	{
		var requestName = typeof(TRequest).Name;

		_logger.LogInformation("Identity Request: {Name} {@Request}",
			requestName, request);

		var response = await next();

		_logger.LogInformation("Identity Response: {Name} {@Response}",
			requestName, response);

		return response;
	}
}