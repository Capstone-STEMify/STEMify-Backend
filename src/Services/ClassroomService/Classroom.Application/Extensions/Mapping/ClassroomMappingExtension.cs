using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using Google.Protobuf.WellKnownTypes;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Classroom;
using static MassTransit.ValidationResultExtensions;

namespace Classroom.Application.Extensions.Mapping
{
    public static class ClassroomMappingExtension
    {
        // Mapping from Domain model to Application Model
        public static ClassroomModel ToClassroomModel(this Domain.Entities.Classroom classroom)
        {
            if (classroom == null)
            {
                throw new ArgumentNullException(nameof(classroom), "Classroom cannot be null");
            }
            return new ClassroomModel
            {
                Id = classroom.Id,
                Name = classroom.Name,
                Description = classroom.Description,
                CreatedAt = classroom.CreatedAt,
                UpdatedAt = classroom.UpdatedAt,
                ClassCode = classroom.ClassCode,
                TeacherId = classroom.TeacherId,
                CoverImageUrl = classroom.CoverImageUrl,
                EndDate = classroom.EndDate,
                Grade = classroom.Grade,
                NumberOfStudents = classroom.Enrollments?.Count ?? 0,
                StartDate = classroom.StartDate,
                ResourceIds = classroom.Resources?.Select(r => r.Id).ToList() ?? [],
                Status = classroom.Status.ToString(),
            };
        }

        // Mapping from application model to domain model
        public static Domain.Entities.Classroom ToClassroomEntity(this CreateClassroomModel createClassroomModel)
        {
            if (createClassroomModel == null)
            {
                throw new ArgumentNullException(nameof(createClassroomModel), "CreateClassroomModel cannot be null");
            }
            return new Domain.Entities.Classroom
            {
                Name = createClassroomModel.Name,
                Description = createClassroomModel.Description,
                TeacherId = createClassroomModel.TeacherId,
                EndDate = createClassroomModel.EndDate,
                Grade = createClassroomModel.Grade,
                StartDate = createClassroomModel.StartDate,
                Status = Domain.Enums.ClassroomStatus.Active, // Default status
            };
        }

        // Map result domain → gRPC
        public static GrpcClassroomModel ToGrpcClassroomModel (this ClassroomModel classroomModel)
        {
            if (classroomModel == null)
            {
                throw new ArgumentNullException(nameof(classroomModel), "ClassroomModel cannot be null");
            }
            return new GrpcClassroomModel
            {
                Id = classroomModel.Id,
                Name = classroomModel.Name,
                Grade = classroomModel.Grade,
                Description = classroomModel.Description,
                CreatedAt = Timestamp.FromDateTime(classroomModel.CreatedAt.ToUniversalTime()),
                UpdatedAt = Timestamp.FromDateTime(classroomModel.UpdatedAt.ToUniversalTime()),
                StartDate = Timestamp.FromDateTime(classroomModel.StartDate.ToDateTime(TimeOnly.MinValue).ToUniversalTime()),
                EndDate = Timestamp.FromDateTime(classroomModel.EndDate.ToDateTime(TimeOnly.MinValue).ToUniversalTime()),
                TeacherId = classroomModel.TeacherId.ToString(),
                ClassCode = classroomModel.ClassCode,
                CoverImageUrl = classroomModel.CoverImageUrl,
                Status = classroomModel.Status,
                NumberOfStudents = classroomModel.NumberOfStudents,
                ResourceIds = { classroomModel.ResourceIds }
            };
        }

        // Map request gRPC → domain params
        public static ClassroomParams ToClassroomParams (this GetClassroomsRequest request)
        {
            return new ClassroomParams
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                OrderBy = request.OrderBy,
                TeacherId = string.IsNullOrWhiteSpace(request.TeacherId)
                                ? null : Guid.TryParse(request.TeacherId, out var guid)
                                ? guid : throw new FormatException("TeacherId is not a valid GUID"),

                Status = System.Enum.IsDefined(typeof(Domain.Enums.ClassroomStatus), (int)request.Status)
                        ? (Domain.Enums.ClassroomStatus?)request.Status
                        : null
            };
        }

        public static CreateClassroomModel ToCreateClassroomModel(this CreateClassroomRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "CreateClassroomRequest cannot be null");
            }
            return new CreateClassroomModel
            {
                Name = request.Name,
                Grade = request.Grade,
                Description = request.Description,
                StartDate = DateOnly.FromDateTime(request.StartDate.ToDateTime()),
                EndDate = DateOnly.FromDateTime(request.EndDate.ToDateTime()),
                TeacherId = Guid.TryParse(request.TeacherId, out var teacherId)
                            ? teacherId : throw new FormatException("TeacherId is not a valid GUID"),
                CoverImageUrl = request.CoverImageUrl
            };
        }
    }
}
