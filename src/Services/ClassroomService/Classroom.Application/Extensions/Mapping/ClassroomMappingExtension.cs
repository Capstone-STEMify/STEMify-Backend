using Classroom.Application.Features.Classrooms.Commands.CreateClassroom;
using Classroom.Application.Features.Classrooms.Commands.UpdateClassroom;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.Classrooms;
using Google.Protobuf.WellKnownTypes;
using Infrastructure.Abstractions.Paging;
using Shared.Helper;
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
                StartDate = classroom.StartDate,
                Courses = classroom.Resources?.Select(r => new CourseModel
                {
                    Id = r.Course.Id,
                    Title = r.Course.Title,
                    Description = r.Course.Description,
                    ImageUrl = r.Course.ImageUrl,
                    AgeRangeLabel = r.Course.AgeRangeLabel,
                    Duration = r.Course.Duration,
                }).ToList() ?? [],
                Status = classroom.Status.ToString(),
                Students =
                    classroom
                        .Enrollments?.Select(e => new StudentModel
                        {
                            Id = e.Student.Id,
                            StudentName = e.Student.StudentName,
                            StudentEmail = e.Student.StudentEmail,
                            StudentImageUrl = e.Student.StudentImageUrl,
                        })
                        .ToList() ?? [],
            };
        }

        // Mapping from application model to domain model
        public static Domain.Entities.Classroom ToClassroomEntity(
            this CreateClassroomCommand command
        )
        {
            if (command == null)
            {
                throw new ArgumentNullException(
                    nameof(CreateClassroomCommand),
                    "CreateClassroomCommand cannot be null"
                );
            }
            return new Domain.Entities.Classroom
            {
                Name = command.Name,
                Description = command.Description,
                TeacherId = command.TeacherId,
                EndDate = command.EndDate,
                Grade = command.Grade,
                StartDate = command.StartDate,
                Status = Domain.Enums.ClassroomStatus.Active, // Default status
            };
        }

        public static void PatchFromCommand(
            this Domain.Entities.Classroom entity,
            UpdateClassroomCommand command
        )
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));
            if (command == null)
                throw new ArgumentNullException(nameof(command));

            if (!string.IsNullOrEmpty(command.Name))
                entity.Name = command.Name;

            if (!string.IsNullOrEmpty(command.Grade))
                entity.Grade = command.Grade;

            if (!string.IsNullOrEmpty(command.Description))
                entity.Description = command.Description;

            if (command.StartDate.HasValue)
                entity.StartDate = command.StartDate.Value;

            if (command.EndDate.HasValue)
                entity.EndDate = command.EndDate.Value;

            entity.UpdatedAt = DateTime.UtcNow; // Update the timestamp on modification
        }

        // Map result domain → gRPC
        public static GrpcClassroomModel ToGrpcClassroomModel(this ClassroomModel classroomModel)
        {
            if (classroomModel == null)
            {
                throw new ArgumentNullException(
                    nameof(classroomModel),
                    "ClassroomModel cannot be null"
                );
            }
            return new GrpcClassroomModel
            {
                Id = classroomModel.Id,
                Name = classroomModel.Name,
                Grade = classroomModel.Grade,
                Description = classroomModel.Description,
                CreatedAt = classroomModel.CreatedAt.ToUtcTimestamp(),
                UpdatedAt = classroomModel.UpdatedAt.ToUtcTimestamp(),
                StartDate = classroomModel.StartDate.ToTimestamp(),
                EndDate = classroomModel.EndDate.ToTimestamp(),
                TeacherId = classroomModel.TeacherId.ToString(),
                ClassCode = classroomModel.ClassCode,
                CoverImageUrl = classroomModel.CoverImageUrl,
                Status = classroomModel.Status,
                NumberOfStudents = classroomModel.NumberOfStudents,
                Courses = 
                {
                    classroomModel.Courses.Select(c => new GrpcCourseModel
                    {
                        Id = c.Id,
                        Title = c.Title,
                        Description = c.Description,
                        ImageUrl = c.ImageUrl,
                        AgeRangeLabel = c.AgeRangeLabel,
                        Duration = c.Duration,
                    }),
                },
                Students =
                {
                    classroomModel.Students.Select(s => new GrpcStudentModel
                    {
                        Id = s.Id.ToString(),
                        StudentName = s.StudentName,
                        StudentImageUrl = s.StudentImageUrl,
                        StudentEmail = s.StudentEmail,
                    }),
                },
            };
        }

        // Map request gRPC → domain params
        public static ClassroomParams ToClassroomParams(this GetClassroomsRequest request)
        {
            return new ClassroomParams
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                OrderBy = request.OrderBy,
                TeacherId =
                    string.IsNullOrWhiteSpace(request.TeacherId) ? null
                    : Guid.TryParse(request.TeacherId, out var guid) ? guid
                    : throw new FormatException("TeacherId is not a valid GUID"),

                Status = System.Enum.IsDefined(
                    typeof(Domain.Enums.ClassroomStatus),
                    (int)request.Status
                )
                    ? (Domain.Enums.ClassroomStatus?)request.Status
                    : null,
            };
        }

        public static CreateClassroomCommand ToCreateClassroomCommand(
            this CreateClassroomRequest request
        )
        {
            if (request == null)
            {
                throw new ArgumentNullException(
                    nameof(request),
                    "CreateClassroomRequest cannot be null"
                );
            }
            return new CreateClassroomCommand
            {
                Name = request.Name,
                Grade = request.Grade,
                Description = request.Description,
                StartDate = request.StartDate.ToDateOnly(),
                EndDate = request.EndDate.ToDateOnly(),
                TeacherId = Guid.TryParse(request.TeacherId, out var teacherId)
                    ? teacherId
                    : throw new FormatException("TeacherId is not a valid GUID"),
                CoverImageUrl = request.CoverImageUrl,
            };
        }

        public static UpdateClassroomCommand ToUpdateClassroomCommand(
            this UpdateClassroomRequest request
        )
        {
            if (request == null)
            {
                throw new ArgumentNullException(
                    nameof(request),
                    "UpdateClassroomRequest cannot be null"
                );
            }
            return new UpdateClassroomCommand
            {
                Id = request.Id,
                Name = request.Name,
                Grade = request.Grade,
                Description = request.Description,
                StartDate = request.StartDate != null ? request.StartDate.ToDateOnly() : null,
                EndDate = request.EndDate != null ? request.EndDate.ToDateOnly() : null,
                CoverImageUrl = request.CoverImageUrl,
            };
        }
    }
}
