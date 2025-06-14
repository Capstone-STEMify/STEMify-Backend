using Business.Extensions.Mapping;
using Business.Models.Classroom;
using CacheRedis.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.ClassroomProxy;
using Shared.Exceptions;
using Shared.Protos.Classroom;

namespace Business.BusinessServices.ClassroomBusiness
{
    public class ClassroomBusiness : IClassroomBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IClassroomServiceProxy _classroomServiceProxy;
        private readonly ILogger<ClassroomBusiness> _logger;
        public ClassroomBusiness(ICacheRedis cache, IClassroomServiceProxy classroomServiceProxy, ILogger<ClassroomBusiness> logger)
        {
            _cache = cache;
            _classroomServiceProxy = classroomServiceProxy;
            _logger = logger;
        }       

        public async Task<ClassroomResponse> GetClassroomByIdAsync(int classroomId)
        {
            var cacheKey = $"{CacheKeys.Key_Classroom_By_Id}{classroomId}";
            ClassroomResponse classroom = null;

            classroom = await _cache.GetAsync<ClassroomResponse>(cacheKey);
            if (classroom != null)
            {
                _logger.LogInformation("Returned classroom {ClassroomId} from cache.", classroomId);
                return classroom;
            }

            var response = await _classroomServiceProxy.GetClassroomByIdAsync(classroomId);
            if( response.Classroom == null)
            {
                _logger.LogWarning("Course {ClassroomId} not found.", classroomId);
                throw new NotFoundException($"Classroom with ID {classroomId} not found.");
            }

            classroom = response.Classroom.ToClassroomResponse();

            await _cache.SetAsync(cacheKey, classroom, TimeSpan.FromDays(1));
            _logger.LogInformation("Cached classroom {ClassroomId}.", classroomId);


            return classroom;
        }

        public async Task<PageList<ClassroomResponse>> GetPagedClassroomsAsync(ClassroomParams classroomParams)
        {
            var request = classroomParams.ToGetClassroomsRequest();
            var result = await _classroomServiceProxy.GetPagedClassroomsAsync(request);
            _logger.LogInformation("Fetched paged course list with {Count} courses.", result.TotalCount);
            
            return result.ToPagedClassroomResponse();
        }
        public Task<GrpcClassroomResponse> CreateClassroomAsync(CreateClassroomRequest request)
        {
            throw new NotImplementedException();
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
