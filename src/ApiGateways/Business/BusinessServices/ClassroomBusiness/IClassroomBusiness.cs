using Business.Models.Classroom;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Classroom;
using Shared.Protos.Resource;

namespace Business.BusinessServices.ClassroomBusiness
{
    public interface IClassroomBusiness
    {
        Task<ClassroomResponse> GetClassroomByIdAsync(int classroomId);
        Task<PageList<ClassroomResponse>> GetPagedClassroomsAsync(ClassroomParams classroomParams);
        Task<GrpcClassroomResponse> CreateClassroomAsync(CreateClassroomRequest request);
        Task<GrpcClassroomResponse> UpdateClassroomAsync(UpdateClassroomRequest request);
        Task DeleteClassroomAsync(int classroomId);
    }
}
