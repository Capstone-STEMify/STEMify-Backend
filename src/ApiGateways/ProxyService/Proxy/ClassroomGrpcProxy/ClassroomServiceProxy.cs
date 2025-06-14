using ProxyService.Proxy.Base;
using ProxyService.Proxy.ClassroomProxy;
using Shared.Exceptions;
using Shared.Protos.Classroom;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.ClassroomGrpcProxy
{
    public class ClassroomServiceProxy : BaseProxy, IClassroomServiceProxy
    {
        private readonly GrpcClassroom.GrpcClassroomClient _client;
        public ClassroomServiceProxy(GrpcClassroom.GrpcClassroomClient client) : base(typeof(ClassroomServiceProxy))
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<GrpcClassroomResponse> GetClassroomByIdAsync(int classroomId)
        {
            try
            {
                var request = new GetClassroomRequest { Id = classroomId };
                var response = await _client.GetClassroomByIdAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Classroom with ID {classroomId}: {ex.Message}", ex);
            }
        }

        public async Task<GrpcPagedClassroomsResponse> GetPagedClassroomsAsync(GetClassroomsRequest request)
        {
            try
            {
                var response = await _client.GetPagedClassroomsAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching paged classrooms: {ex.Message}", ex);
            }
        }

        public async Task<GrpcClassroomResponse> CreateClassroomAsync(CreateClassroomRequest request)
        {
            try
            {
                var response = await _client.CreateClassroomAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Classroom: {ex.Message}", ex);
            }
        }

        public Task DeleteClassroomAsync(int classroomId)
        {
            throw new NotImplementedException();
        }

        public Task<GrpcClassroomResponse> UpdateClassroomAsync(UpdateClassroomRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
