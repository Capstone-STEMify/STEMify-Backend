using MediatR;
using ProxyService.Proxy.Base;
using ProxyService.Proxy.ClassroomProxy;
using Shared.Protos.Classroom;

namespace ProxyService.Proxy.ClassroomGrpcProxy
{
    public class ClassroomServiceProxy : BaseProxy, IClassroomServiceProxy
    {
        private readonly GrpcClassroom.GrpcClassroomClient _client;

        public ClassroomServiceProxy(GrpcClassroom.GrpcClassroomClient client)
            : base(typeof(ClassroomServiceProxy))
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<GrpcClassroomResponse> GetClassroomByIdAsync(int classroomId)
        {
            var request = new GetClassroomRequest { Id = classroomId };
            var response = await _client.GetClassroomByIdAsync(request);
            return response;
        }

        public async Task<GrpcPagedClassroomsResponse> GetPagedClassroomsAsync(
            GetClassroomsRequest request
        )
        {
            var response = await _client.GetPagedClassroomsAsync(request);
            return response;
        }

        public async Task<GrpcClassroomResponse> CreateClassroomAsync(
            CreateClassroomRequest request
        )
        {
            var response = await _client.CreateClassroomAsync(request);
            return response;
        }

        public async Task<DeleteClassroomResponse> DeleteClassroomAsync(int classroomId)
        {
            return (
                await _client.DeleteClassroomAsync(new DeleteClassroomRequest { Id = classroomId })
            );
        }

        public async Task<GrpcClassroomResponse> UpdateClassroomAsync(
            UpdateClassroomRequest request
        )
        {
            var response = await _client.UpdateClassroomAsync(request);
            return response;
        }
    }
}
