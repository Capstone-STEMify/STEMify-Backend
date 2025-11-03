using Classroom.Application.Models.EnrollmentModels;

namespace Classroom.Application.Common.Interfaces.Grpc
{
    public interface IGrpcUserClient
    {
        Task<UserModel> GetUserByIdAsync(Guid id);
        Task<List<UserModel>> GetUsersByEmailsAsync(List<string> emails);
    }
}
