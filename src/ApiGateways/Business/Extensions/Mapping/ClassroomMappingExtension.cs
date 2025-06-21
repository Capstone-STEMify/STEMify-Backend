using Business.Models.Classroom;
using Google.Protobuf.WellKnownTypes;
using Infrastructure.Abstractions.Paging;
using Shared.Helper;
using Shared.Protos.Classroom;
using ClassroomStatus = Shared.Protos.Classroom.ClassroomStatus;

namespace Business.Extensions.Mapping
{
    public static class ClassroomMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static ClassroomResponse ToClassroomResponse(
            this GrpcClassroomModel grpcClassroomModel
        )
        {
            if (grpcClassroomModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcClassroomModel),
                    "GRPC Classroom model cannot be null"
                );
            }
            return new ClassroomResponse
            {
                Id = grpcClassroomModel.Id,
                Name = grpcClassroomModel.Name,
                Grade = grpcClassroomModel.Grade,
                Description = grpcClassroomModel.Description,
                CreatedAt = grpcClassroomModel.CreatedAt.ToDateTime(),
                UpdatedAt = grpcClassroomModel.UpdatedAt.ToDateTime(),
                StartDate = grpcClassroomModel.StartDate.ToDateOnly(),
                EndDate = grpcClassroomModel.EndDate.ToDateOnly(),
                TeacherId = Guid.TryParse(grpcClassroomModel.TeacherId, out var guid)
                    ? guid
                    : throw new FormatException("TeacherId is not a valid GUID"),
                ClassCode = grpcClassroomModel.ClassCode,
                CoverImageUrl = grpcClassroomModel.CoverImageUrl,
                Status = grpcClassroomModel.Status,
                NumberOfStudents = grpcClassroomModel.NumberOfStudents,

                Courses = grpcClassroomModel.Courses.Select(c => new Course
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    AgeRangeLabel = c.AgeRangeLabel,
                    Duration = c.Duration,
                }).ToList(),

                Students = grpcClassroomModel
                    .Students.Select(s => new Student
                    {
                        Id = s.Id,
                        StudentName = s.StudentName,
                        StudentEmail = s.StudentEmail,
                        StudentImageUrl = s.StudentImageUrl,
                    })
                    .ToList(),
            };
        }

        public static PageList<ClassroomResponse> ToPagedClassroomResponse(
            this GrpcPagedClassroomsResponse grpcPagedClassroomsResponse
        )
        {
            if (grpcPagedClassroomsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedClassroomsResponse),
                    "GRPC Paged Classrooms response cannot be null"
                );
            }
            var items = grpcPagedClassroomsResponse
                .Classrooms.Select(c => c.ToClassroomResponse())
                .ToList();
            return new PageList<ClassroomResponse>(
                items,
                grpcPagedClassroomsResponse.PageNumber,
                grpcPagedClassroomsResponse.PageSize,
                grpcPagedClassroomsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateClassroomRequest TocreateClassroomRequest(
            this ClassroomCreateRequest classroomCreate
        )
        {
            if (classroomCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(classroomCreate),
                    "Classroom create request cannot be null"
                );
            }
            return new CreateClassroomRequest
            {
                Name = classroomCreate.Name,
                Grade = classroomCreate.Grade,
                Description = classroomCreate.Description,
                StartDate = classroomCreate.StartDate.ToTimestamp(),
                EndDate = classroomCreate.EndDate.ToTimestamp(),
                TeacherId = classroomCreate.TeacherId.ToString(),
                CoverImageUrl = classroomCreate.CoverImageUrl,
            };
        }

        public static GetClassroomsRequest ToGetClassroomsRequest(
            this ClassroomParams classroomParams
        )
        {
            if (classroomParams == null)
            {
                throw new ArgumentNullException(
                    nameof(classroomParams),
                    "Classroom parameters cannot be null"
                );
            }
            return new GetClassroomsRequest
            {
                PageNumber = classroomParams.PageNumber,
                PageSize = classroomParams.PageSize,
                Search = classroomParams.Search ?? string.Empty,
                OrderBy = classroomParams.OrderBy ?? string.Empty,
                TeacherId = classroomParams.TeacherId ?? string.Empty,
                Status = classroomParams.Status.HasValue
                    ? (ClassroomStatus)classroomParams.Status.Value
                    : ClassroomStatus.Unknown,
            };
        }

        public static UpdateClassroomRequest ToUpdateClassroomRequest(
            this ClassroomUpdateRequest classroomUpdate
        )
        {
            if (classroomUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(classroomUpdate),
                    "Classroom update request cannot be null"
                );
            }
            return new UpdateClassroomRequest
            {
                Name = classroomUpdate.Name,
                Grade = classroomUpdate.Grade,
                Description = classroomUpdate.Description,
                StartDate = classroomUpdate.StartDate.HasValue
                    ? classroomUpdate.StartDate.Value.ToTimestamp()
                    : null,
                EndDate = classroomUpdate.EndDate.HasValue
                    ? classroomUpdate.EndDate.Value.ToTimestamp()
                    : null,
                CoverImageUrl = classroomUpdate.CoverImageUrl,
            };
        }
    }
}
