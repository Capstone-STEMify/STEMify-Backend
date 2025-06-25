using Shared.Protos.Classroom;

namespace ProxyService.Proxy.ClassroomResourceProxy
{
    public interface IClassroomResourceServiceProxy
    {
        Task<GrpcPagedClassroomResourcesResponse> GetPagedClassroomResourcesAsync(
            GetClassroomResourcesRequest request
        );
        Task<GrpcClassroomResourceResponse> CreateClassroomResourceAsync(
            CreateClassroomResourceRequest request
        );
        Task<DeleteClassroomResourceResponse> DeleteClassroomResourceAsync(int id);
    }
}
