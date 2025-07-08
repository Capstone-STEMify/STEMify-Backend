using ProxyService.Proxy.Base;
using ProxyService.Proxy.ClassroomGrpcProxy;
using Shared.Protos.Classroom;

namespace ProxyService.Proxy.ClassroomResourceProxy
{
    public class ClassroomResourceServiceProxy : BaseProxy, IClassroomResourceServiceProxy
    {
        private readonly GrpcClassroomResource.GrpcClassroomResourceClient _client;

        public ClassroomResourceServiceProxy(
            GrpcClassroomResource.GrpcClassroomResourceClient client
        )
            : base(typeof(ClassroomServiceProxy))
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<GrpcClassroomResourceResponse> CreateClassroomResourceAsync(
            CreateClassroomResourceRequest request
        )
        {
            var response = await _client.CreateClassroomResourceAsync(request);
            return response;
        }

        public async Task<DeleteClassroomResourceResponse> DeleteClassroomResourceAsync(int id)
        {
            return (
                await _client.DeleteClassroomResourceAsync(
                    new DeleteClassroomResourceRequest { Id = id }
                )
            );
        }

        public async Task<GrpcPagedClassroomResourcesResponse> GetPagedClassroomResourcesAsync(
            GetClassroomResourcesRequest request
        )
        {
            var response = await _client.GetClassroomResourcesAsync(request);
            return response;
        }
    }
}
