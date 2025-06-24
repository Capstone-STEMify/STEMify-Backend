using Business.Models.Classroom;
using Business.Models.ClassroomResource;
using Infrastructure.Abstractions.Paging;
using Shared.Helper;
using Shared.Protos.Classroom;

namespace Business.Extensions.Mapping
{
    public static class ClassroomResourceMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static ClassroomResourceResponse ToClassroomResourceResponse(
            this GrpcClassroomResourceModel grpcClassroomResourceModel
        )
        {
            return new ClassroomResourceResponse
            {
                Id = grpcClassroomResourceModel.Id,
                ClassroomId = grpcClassroomResourceModel.ClassroomId,
                Course = new Models.ClassroomResource.Course
                {
                    Id = grpcClassroomResourceModel.Course.Id,
                    Title = grpcClassroomResourceModel.Course.Title,
                    ImageUrl = grpcClassroomResourceModel.Course.ImageUrl,
                    Description = grpcClassroomResourceModel.Course.Description,
                    Duration = grpcClassroomResourceModel.Course.Duration,
                    AgeRangeLabel = grpcClassroomResourceModel.Course.AgeRangeLabel,
                },
            };
        }

        public static PageList<ClassroomResourceResponse> ToPagedClassroomResourcesResponse(
            this GrpcPagedClassroomResourcesResponse grpcPagedClassroomResourcesResponse
        )
        {
            var items = grpcPagedClassroomResourcesResponse
                .ClassroomResources.Select(c => c.ToClassroomResourceResponse())
                .ToList();
            return new PageList<ClassroomResourceResponse>(
                items,
                grpcPagedClassroomResourcesResponse.PageNumber,
                grpcPagedClassroomResourcesResponse.PageSize,
                grpcPagedClassroomResourcesResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request
        public static GetClassroomResourcesRequest ToGetClassroomResourcesRequest(
            this ClassroomResourceParams classroomResourceParams
        )
        {
            if (classroomResourceParams == null)
            {
                throw new ArgumentNullException(
                    nameof(classroomResourceParams),
                    "Classroom resource parameters cannot be null"
                );
            }
            return new GetClassroomResourcesRequest
            {
                PageNumber = classroomResourceParams.PageNumber,
                PageSize = classroomResourceParams.PageSize,
                Search = classroomResourceParams.Search ?? string.Empty,
                OrderBy = classroomResourceParams.OrderBy ?? string.Empty,
            };
        }

        public static CreateClassroomResourceRequest TocreateClassroomResouceRequest(
            this ClassroomResourceCreateRequest classroomResourceCreate
        )
        {
            return new CreateClassroomResourceRequest
            {
                ClassroomId = classroomResourceCreate.ClassroomId,
                CourseId = classroomResourceCreate.CourseId,
            };
        }

    }
}
