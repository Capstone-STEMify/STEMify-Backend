using Order.Application.Models;
using Shared.Protos.User;

namespace Order.Application.Common.Interfaces.Grpc
{
    public interface IGrpcUserClient
    {
        Task<GrpcUserResponse> GetUserByIdAsync(Guid id);
        Task<CheckUserExistsResponse> CheckUserExists(List<string> email);
        Task<IReadOnlyList<OrganizationAdminInfo>> GetOrganizationAdminsAsync(
            int organizationId,
            CancellationToken cancellationToken = default);
    }
}
