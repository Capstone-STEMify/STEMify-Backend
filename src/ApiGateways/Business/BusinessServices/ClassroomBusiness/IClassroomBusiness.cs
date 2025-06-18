using Business.Models.Classroom;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.ClassroomBusiness
{
    public interface IClassroomBusiness
    {
        Task<ClassroomResponse> GetClassroomByIdAsync(int classroomId);
        Task<PageList<ClassroomResponse>> GetPagedClassroomsAsync(ClassroomParams classroomParams);
        Task<ClassroomResponse> CreateClassroomAsync(ClassroomCreateRequest classroomCreate);
        Task<ClassroomResponse> UpdateClassroomAsync(
            int classroomId,
            ClassroomUpdateRequest classroomUpdate
        );
        Task<bool> DeleteClassroomAsync(int classroomId);
    }
}
