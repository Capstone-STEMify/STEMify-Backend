using Business.Models.Classroom;
using Grpc.Core;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Classroom;
using Shared.Protos.Resource;
using ClassroomStatus = Shared.Protos.Classroom.ClassroomStatus;

namespace Business.Extensions.Mapping
{
    public static class ClassroomMappingExtension
    {
        // Mapping from GRPC Model to Domain Model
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
                EndDate = DateOnly.FromDateTime(grpcClassroomModel.CreatedAt.ToDateTime()),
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


        // Mapping from Domain Model to GRPC Model

        public static ClassroomCreateRequest ToClassroomCreateRequest(this CreateClassroomRequest grpcClassroomRequest)
        {
            if (grpcClassroomRequest == null)
            {
                throw new ArgumentNullException(nameof(grpcClassroomRequest), "GRPC Classroom request cannot be null");
            }
            return new ClassroomCreateRequest
            {
                Name = grpcClassroomRequest.Name,
                Grade = grpcClassroomRequest.Grade,
                Description = grpcClassroomRequest.Description,
                StartDate = DateOnly.FromDateTime(grpcClassroomRequest.StartDate.ToDateTime()),
                EndDate = DateOnly.FromDateTime(grpcClassroomRequest.EndDate.ToDateTime()),
                TeacherId = Guid.TryParse(grpcClassroomRequest.TeacherId, out var guid)
                            ? guid : throw new FormatException("TeacherId is not a valid GUID"),
                CoverImageUrl = grpcClassroomRequest.CoverImageUrl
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

        
    }
}
