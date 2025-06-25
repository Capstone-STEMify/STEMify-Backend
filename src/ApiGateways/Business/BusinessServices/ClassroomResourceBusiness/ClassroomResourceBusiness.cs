using Business.Extensions.Mapping;
using Business.Models.ClassroomResource;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.ClassroomResourceProxy;

namespace Business.BusinessServices.ClassroomResourceBusiness
{
    public class ClassroomResourceBusiness : IClassroomResourceBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IClassroomResourceServiceProxy _classroomResourceServiceProxy;
        private readonly ILogger<ClassroomResourceBusiness> _logger;

        public ClassroomResourceBusiness(
            ICacheRedis cache,
            IClassroomResourceServiceProxy classroomResourceServiceProxy,
            ILogger<ClassroomResourceBusiness> logger
        )
        {
            _cache = cache;
            _classroomResourceServiceProxy = classroomResourceServiceProxy;
            _logger = logger;
        }

        public async Task<ClassroomResourceResponse> CreateClassroomResourceAsync(
            ClassroomResourceCreateRequest classroomResourceCreate
        )
        {
            var request = classroomResourceCreate.TocreateClassroomResouceRequest();
            var result = await _classroomResourceServiceProxy.CreateClassroomResourceAsync(request);
            _logger.LogInformation("Created classroom resource {Id}.", result.ClassroomResource.Id);
            var response = result.ClassroomResource.ToClassroomResourceResponse();
            return response;
        }

        public async Task<bool> DeleteClassroomResourceAsync(int id)
        {
            var result = await _classroomResourceServiceProxy.DeleteClassroomResourceAsync(id);
            _logger.LogInformation("Deleted classroom resource {Id} via gRPC.", id);
            return result.Success;
        }

        public async Task<PageList<ClassroomResourceResponse>> GetPagedClassroomResourcesAsync(
            int classroomId,
            ClassroomResourceParams classroomResourceParams
        )
        {
            var request = classroomResourceParams.ToGetClassroomResourcesRequest();
            request.ClassroomId = classroomId;
            var result = await _classroomResourceServiceProxy.GetPagedClassroomResourcesAsync(
                request
            );
            _logger.LogInformation(
                "Fetched paged classroom resource list with {Count} classroom resources.",
                result.TotalCount
            );

            return result.ToPagedClassroomResourcesResponse();
        }
    }
}
