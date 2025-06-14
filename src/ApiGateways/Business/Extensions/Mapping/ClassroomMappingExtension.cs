using Business.Models.Classroom;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Classroom;
using Shared.Protos.Resource;
using ClassroomStatus = Shared.Protos.Classroom.ClassroomStatus;

namespace Business.Extensions.Mapping
{
    public static class ClassroomMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static ClassroomResponse ToClassroomResponse(this GrpcClassroomModel grpcClassroomModel)
        {
            if (grpcClassroomModel == null)
            {
                throw new ArgumentNullException(nameof(grpcClassroomModel), "GRPC Classroom model cannot be null");
            }
            return new ClassroomResponse
            {
                Id = grpcClassroomModel.Id,
                Name = grpcClassroomModel.Name,
                Grade = grpcClassroomModel.Grade,
                Description = grpcClassroomModel.Description,
                CreatedAt = grpcClassroomModel.CreatedAt.ToDateTime(),
                UpdatedAt = grpcClassroomModel.UpdatedAt.ToDateTime(),
                StartDate = DateOnly.FromDateTime(grpcClassroomModel.StartDate.ToDateTime()),
                EndDate = DateOnly.FromDateTime(grpcClassroomModel.EndDate.ToDateTime()),
                TeacherId = Guid.TryParse(grpcClassroomModel.TeacherId, out var guid)
                            ? guid : throw new FormatException("TeacherId is not a valid GUID"),
                ClassCode = grpcClassroomModel.ClassCode,
                CoverImageUrl = grpcClassroomModel.CoverImageUrl,
                Status = grpcClassroomModel.Status,
                NumberOfStudents = grpcClassroomModel.NumberOfStudents,
                ResourceIds = grpcClassroomModel.ResourceIds
            };
        }
        public static PageList<ClassroomResponse> ToPagedClassroomResponse(this GrpcPagedClassroomsResponse grpcPagedClassroomsResponse)
        {
            if (grpcPagedClassroomsResponse == null)
            {
                throw new ArgumentNullException(nameof(grpcPagedClassroomsResponse), "GRPC Paged Classrooms response cannot be null");
            }
            var items = grpcPagedClassroomsResponse.Classrooms.Select(c => c.ToClassroomResponse()).ToList();
            return new PageList<ClassroomResponse>(items, grpcPagedClassroomsResponse.PageNumber, grpcPagedClassroomsResponse.PageSize, grpcPagedClassroomsResponse.TotalCount);
        }


        // Mapping from Request Model to GRPC request

        public static CreateClassroomRequest TocreateClassroomRequest(this ClassroomCreateRequest classroomCreate)
        {
            if (classroomCreate == null)
            {
                throw new ArgumentNullException(nameof(classroomCreate), "Classroom create request cannot be null");
            }
            return new CreateClassroomRequest
            {
                Name = classroomCreate.Name,
                Grade = classroomCreate.Grade,
                Description = classroomCreate.Description,
                StartDate = Timestamp.FromDateTime(classroomCreate.StartDate.ToDateTime(TimeOnly.MinValue).ToUniversalTime()),
                EndDate = Timestamp.FromDateTime(classroomCreate.EndDate.ToDateTime(TimeOnly.MinValue).ToUniversalTime()),
                TeacherId = classroomCreate.TeacherId.ToString(),
                CoverImageUrl = classroomCreate.CoverImageUrl
            };
        }

        public static GetClassroomsRequest ToGetClassroomsRequest(this ClassroomParams classroomParams)
        {
            if (classroomParams == null)
            {
                throw new ArgumentNullException(nameof(classroomParams), "Classroom parameters cannot be null");
            }
            return new GetClassroomsRequest
            {
                PageNumber = classroomParams.PageNumber,
                PageSize = classroomParams.PageSize,
                Search = classroomParams.Search ?? string.Empty,
                OrderBy = classroomParams.OrderBy ?? string.Empty,
                TeacherId = classroomParams.TeacherId,
                Status = classroomParams.Status.HasValue ? (ClassroomStatus)classroomParams.Status.Value : ClassroomStatus.Unknown
            };
        }

        public static UpdateClassroomRequest ToUpdateClassroomRequest(this ClassroomUpdateRequest classroomUpdate)
        {
            if (classroomUpdate == null)
            {
                throw new ArgumentNullException(nameof(classroomUpdate), "Classroom update request cannot be null");
            }
            return new UpdateClassroomRequest
            {
                Name = classroomUpdate.Name,
                Grade = classroomUpdate.Grade,
                Description = classroomUpdate.Description,
                StartDate = classroomUpdate.StartDate.HasValue ? Timestamp.FromDateTime(classroomUpdate.StartDate.Value.ToDateTime(TimeOnly.MinValue).ToUniversalTime()) : null,
                EndDate = classroomUpdate.EndDate.HasValue ? Timestamp.FromDateTime(classroomUpdate.EndDate.Value.ToDateTime(TimeOnly.MinValue).ToUniversalTime()) : null,
                CoverImageUrl = classroomUpdate.CoverImageUrl
            };
        }
    }
}
