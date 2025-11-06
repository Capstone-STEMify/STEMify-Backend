using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Exceptions;
using System.Text.Json;

namespace Infrastructure.Middlewares
{
    public class GrpcExceptionInterceptor : Interceptor
    {
        private readonly ILogger<GrpcExceptionInterceptor> _logger;
        private readonly IHostEnvironment _env;
        private readonly JsonSerializerOptions _jsonOptions;

        public GrpcExceptionInterceptor(
            ILogger<GrpcExceptionInterceptor> logger,
            IHostEnvironment env
        )
        {
            _logger = logger;
            _env = env;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
        }

        public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
            TRequest request,
            ServerCallContext context,
            UnaryServerMethod<TRequest, TResponse> continuation
        )
        {
            try
            {
                return await continuation(request, context);
            }
            catch (NotFoundException ex)
            {
                _logger.LogWarning(ex, "NotFoundException: {Message}", ex.Message);
                throw CreateRpcException(StatusCode.NotFound, ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "NotFoundException: {Message}", ex.Message);
                throw CreateRpcException(StatusCode.NotFound, ex.Message);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "ArgumentException: {Message}", ex.Message);
                throw CreateRpcException(StatusCode.InvalidArgument, ex.Message);
            }
            catch (FormatException ex)
            {
                _logger.LogWarning(ex, "FormatException: {Message}", ex.Message);
                throw CreateRpcException(StatusCode.InvalidArgument, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "InvalidOperationException: {Message}", ex.Message);
                throw CreateRpcException(StatusCode.InvalidArgument, ex.Message);
            }
            catch (FluentValidation.ValidationException ex)
            {
                var errors = ex.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList();
                var detailMessage = string.Join(" | ", errors);

                _logger.LogWarning(ex, "Validation failed: {Errors}", detailMessage);
                throw CreateRpcException(StatusCode.InvalidArgument, detailMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                var message = _env.IsDevelopment() ? ex.Message : "An unexpected error occurred.";
                throw CreateRpcException(StatusCode.Internal, message);
            }
        }

        private RpcException CreateRpcException(StatusCode statusCode, string message)
        {
            //var error = new ApiErrorResult(message, (int)statusCode, "gRPC service error");
            //var errorJson = JsonSerializer.Serialize(error, _jsonOptions);
            return new RpcException(new Status(statusCode, message));
        }
    }
}
