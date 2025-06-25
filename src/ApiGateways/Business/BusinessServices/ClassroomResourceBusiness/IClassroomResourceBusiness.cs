using Business.Models.ClassroomResource;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.ClassroomResourceBusiness
{
    public interface IClassroomResourceBusiness
    {
        Task<PageList<ClassroomResourceResponse>> GetPagedClassroomResourcesAsync(
            int classroomId,
            ClassroomResourceParams classroomResourceParams
        );
        Task<ClassroomResourceResponse> CreateClassroomResourceAsync(
            ClassroomResourceCreateRequest classroomCreate
        );
        Task<bool> DeleteClassroomResourceAsync(int id);
    }
}
