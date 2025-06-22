using Classroom.Application.Features.Resources.Commands.CreateResource;
using Classroom.Application.Models.ClassroomModels;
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
