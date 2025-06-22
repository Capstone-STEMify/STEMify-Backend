using Business.Extensions.Mapping;
using Business.Models.Classroom;
using CacheRedis.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.ClassroomProxy;
using Shared.Protos.Classroom;

namespace Business.BusinessServices.ClassroomBusiness
{
    public class ClassroomBusiness : IClassroomBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IClassroomServiceProxy _classroomServiceProxy;
        private readonly ILogger<ClassroomBusiness> _logger;

        public ClassroomBusiness(
            ICacheRedis cache,
            IClassroomServiceProxy classroomServiceProxy,
            ILogger<ClassroomBusiness> logger
        )
        {
            _cache = cache;
            _classroomServiceProxy = classroomServiceProxy;
            _logger = logger;
        }

        public async Task<ClassroomResponse> GetClassroomByIdAsync(int classroomId)
        {
            var cacheKey = $"{CacheKeys.Key_Classroom_By_Id}{classroomId}";
            ClassroomResponse classroom = null;

            //classroom = await _cache.GetAsync<ClassroomResponse>(cacheKey);
            //if (classroom != null)
            //{
            //    _logger.LogInformation("Returned classroom {ClassroomId} from cache.", classroomId);
            //    return classroom;
            //}

            var response = await _classroomServiceProxy.GetClassroomByIdAsync(classroomId);
            classroom = response.Classroom.ToClassroomResponse();

            //await _cache.SetAsync(cacheKey, classroom, TimeSpan.FromDays(1));
            //_logger.LogInformation("Cached classroom {ClassroomId}.", classroomId);

            return classroom;
        }

        public async Task<PageList<ClassroomResponse>> GetPagedClassroomsAsync(
            ClassroomParams classroomParams
        )
        {
            var request = classroomParams.ToGetClassroomsRequest();
            var result = await _classroomServiceProxy.GetPagedClassroomsAsync(request);
            _logger.LogInformation(
                "Fetched paged course list with {Count} courses.",
                result.TotalCount
            );

            return result.ToPagedClassroomResponse();
        }

        public async Task<ClassroomResponse> CreateClassroomAsync(
            ClassroomCreateRequest classroomCreate
        )
        {
            var request = classroomCreate.TocreateClassroomRequest();
            var result = await _classroomServiceProxy.CreateClassroomAsync(request);
            _logger.LogInformation("Created classroom {Id}.", result.Classroom.Id);
            var response = result.Classroom.ToClassroomResponse();
            return response;
        }

        public async Task<bool> DeleteClassroomAsync(int classroomId)
        {
            var result = await _classroomServiceProxy.DeleteClassroomAsync(classroomId);
            _logger.LogInformation("Deleted classroom {Id} via gRPC.", classroomId);
            return result.Success;
        }

        public async Task<ClassroomResponse> UpdateClassroomAsync(
            int id,
            ClassroomUpdateRequest classroomUpdate
        )
        {
            var request = classroomUpdate.ToUpdateClassroomRequest();
            request.Id = id;
            var result = await _classroomServiceProxy.UpdateClassroomAsync(request);
            _logger.LogInformation("Updated classroom {Id} via gRPC.", id);
            var response = result.Classroom.ToClassroomResponse();
            return response;
        }
    }
}
