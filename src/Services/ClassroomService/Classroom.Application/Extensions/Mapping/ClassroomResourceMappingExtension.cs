using Classroom.Application.Features.Resources.Commands.CreateResource;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.ClassroomResources;
using Classroom.Domain.Entities;
using Shared.Protos.Classroom;

namespace Classroom.Application.Extensions.Mapping
{
    public static class ClassroomResourceMappingExtension
    {
        public static ClassroomResourceModel ToClassroomResourceModel( this ClassroomResource classroomResource)
        {
            return new ClassroomResourceModel
            {
                Id = classroomResource.Id,
                ClassroomId = classroomResource.ClassroomId,
                Course = new CourseModel
                {
                    Id = classroomResource.Course.Id,
                    Title = classroomResource.Course.Title,
                    Description = classroomResource.Course.Description,
                    ImageUrl = classroomResource.Course.ImageUrl,
                    AgeRangeLabel = classroomResource.Course.AgeRangeLabel,
                    Duration = classroomResource.Course.Duration,
                }
            };
        }

        public static CreateClassroomResourceCommand ToCreateClassroomResourceCommand(this CreateClassroomResourceRequest request)
        {
            return new CreateClassroomResourceCommand
            {
                ClassroomId = request.ClassroomId,
                CourseId = request.CourseId,
            };
        }

        // Map request gRPC → domain params
        public static ClassroomResourceParams ToClassroomResourceParams(this GetClassroomResourcesRequest request)
        {
            return new ClassroomResourceParams
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                OrderBy = request.OrderBy,
                ClassroomId = request.ClassroomId
            };
        }

        public static GrpcClassroomResourceModel ToGrpcClassroomResourceModel(this ClassroomResourceModel model)
        {
            return new GrpcClassroomResourceModel
            {
                Id = model.Id,
                ClassroomId = model.ClassroomId,
                Course = new GrpcCourseModel
                {
                    Id = model.Course.Id,
                    Title = model.Course.Title,
                    Description = model.Course.Description,
                    ImageUrl = model.Course.ImageUrl,
                    AgeRangeLabel = model.Course.AgeRangeLabel,
                    Duration = model.Course.Duration
                }
            };
        }
    }
}
