using Microsoft.Extensions.Logging;
using Order.Application.Common.Interfaces.Grpc;
using Shared.Exceptions;
using Shared.Protos.User;

namespace Order.Infrastructure.Services.Grpc
{
    public class GrpcUserClient : IGrpcUserClient
    {
        private readonly ILogger<GrpcUserClient> _logger;
        private readonly GrpcUser.GrpcUserClient _client;

        public GrpcUserClient(ILogger<GrpcUserClient> logger, GrpcUser.GrpcUserClient client)
        {
            _logger = logger;
            _client = client;
        }

        public async Task<GrpcUserResponse> GetUserByIdAsync(Guid id)
        {
            _logger.LogInformation("Calling GRPC Service to get user by id: {id}", id);

            var request = new GetUserRequest { Id = id.ToString() };
            var response = await _client.GetUserByIdAsync(request);

            if (response == null)
            {
                _logger.LogWarning("No user found for id: {id}", id);
                throw new NotFoundException("No user found");
            }


            return response;
        }

        public async Task<CheckUserExistsResponse> CheckUserExists(List<string> emails)
        {
            if (emails == null || emails.Count == 0)
                throw new ArgumentException("Email list cannot be null or empty", nameof(emails));

            // Deduplicate emails
            var uniqueEmails = emails
                .Where(e => !string.IsNullOrWhiteSpace(e))
                .Select(e => e.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            _logger.LogInformation(
                "Calling identity-api to check user existence for {Count} email(s): {Emails}",
                uniqueEmails.Count,
                string.Join(", ", uniqueEmails));

            try
            {
                var request = new CheckUserExistsRequest();
                request.Emails.AddRange(uniqueEmails);

                var response = await _client.CheckUserExistsAsync(request);

                if (response == null)
                {
                    _logger.LogError("Null response received from identity-api");
                    throw new InvalidOperationException("No response received from identity service");
                }

                _logger.LogInformation(
                    "Identity-api returned results for {Count} user(s)",
                    response.Results?.Count ?? 0);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling identity-api to check user existence");
                throw;
            }
        }
    }
}
