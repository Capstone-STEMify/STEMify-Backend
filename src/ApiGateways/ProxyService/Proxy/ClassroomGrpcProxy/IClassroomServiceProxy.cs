using Shared.Protos.Classroom;

namespace ProxyService.Proxy.ClassroomProxy
{
    public interface IClassroomServiceProxy
    {
        Task<GrpcClassroomResponse> GetClassroomByIdAsync(int classroomId);
        Task<GrpcPagedClassroomsResponse> GetPagedClassroomsAsync(GetClassroomsRequest request);
        Task<GrpcClassroomResponse> CreateClassroomAsync(CreateClassroomRequest request);
        Task<GrpcClassroomResponse> UpdateClassroomAsync(UpdateClassroomRequest request);
        Task<DeleteClassroomResponse> DeleteClassroomAsync(int classroomId);
    }
}
