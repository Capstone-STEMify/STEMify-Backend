using Business.Models.Classroom;
using Business.Models.Enrollment;
using Infrastructure.Abstractions.Paging;
using Shared.Helper;
using Shared.Protos.Classroom;
using Shared.Protos.Enrollment;
using System.Runtime.CompilerServices;

namespace Business.Extensions.Mapping
{
    public static class EnrollmentMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static EnrollmentResponse ToEnrollmentResponse(this GrpcEnrollmentModel grpcEnrollmentModel)
        {
            if (grpcEnrollmentModel == null)
            {
                throw new ArgumentNullException(nameof(grpcEnrollmentModel), "GRPC Enrollment model cannot be null");
            }
            return new EnrollmentResponse
            {
                Id = grpcEnrollmentModel.Id,
                StudentId = grpcEnrollmentModel.StudentId,
                ClassroomId = grpcEnrollmentModel.ClassroomId,
                ClassroomName = grpcEnrollmentModel.ClassroomName,
                CoverImageUrl = grpcEnrollmentModel.CoverImageUrl,
                EnrolledAt = grpcEnrollmentModel.EnrolledAt.ToDateTime(),
                Status = grpcEnrollmentModel.Status
            };
        }

        public static PageList<EnrollmentResponse> ToPagedEnrollmentResponse(this GrpcPagedEnrollmentsResponse grpcPagedEnrollmentsResponse)
        {
            if (grpcPagedEnrollmentsResponse == null)
            {
                throw new ArgumentNullException(nameof(grpcPagedEnrollmentsResponse), "GRPC Paged Enrollment response cannot be null");
            }
            var items = grpcPagedEnrollmentsResponse.Enrollments.Select(c => c.ToEnrollmentResponse()).ToList();
            return new PageList<EnrollmentResponse>(items, grpcPagedEnrollmentsResponse.PageNumber, grpcPagedEnrollmentsResponse.PageSize, grpcPagedEnrollmentsResponse.TotalCount);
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
                StartDate = classroomCreate.StartDate.ToTimestamp(),
                EndDate = classroomCreate.EndDate.ToTimestamp(),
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
                TeacherId = classroomParams.TeacherId ?? string.Empty,
                Status = classroomParams.Status.HasValue ? (ClassroomStatus)classroomParams.Status.Value : ClassroomStatus.Unknown
            };
        }
    }
}
