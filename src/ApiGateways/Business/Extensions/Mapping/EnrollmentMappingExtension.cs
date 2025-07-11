using Business.Models.Enrollment;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Enrollment;
using EnrollmentStatus = Shared.Protos.Enrollment.EnrollmentStatus;

namespace Business.Extensions.Mapping
{
    public static class EnrollmentMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static EnrollmentResponse ToEnrollmentResponse(
            this GrpcEnrollmentModel grpcEnrollmentModel
        )
        {
            if (grpcEnrollmentModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcEnrollmentModel),
                    "GRPC Enrollment model cannot be null"
                );
            }
            return new EnrollmentResponse
            {
                Id = grpcEnrollmentModel.Id,
                StudentId = grpcEnrollmentModel.StudentId,
                CourseId = grpcEnrollmentModel.CourseId,
                CourseTitle = grpcEnrollmentModel.CourseTitle,
                CoverImageUrl = grpcEnrollmentModel.CoverImageUrl,
                Description = grpcEnrollmentModel.Description,
                Duration = grpcEnrollmentModel.Duration,
                AgeRangeLabel = grpcEnrollmentModel.AgeRangeLabel,
                CompletedAt = grpcEnrollmentModel.CompletedAt?.ToDateTime(),
                EnrolledAt = grpcEnrollmentModel.EnrolledAt.ToDateTime(),
                Status = grpcEnrollmentModel.Status,
            };
        }

        public static PageList<EnrollmentResponse> ToPagedEnrollmentResponse(
            this GrpcPagedEnrollmentsResponse grpcPagedEnrollmentsResponse
        )
        {
            if (grpcPagedEnrollmentsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedEnrollmentsResponse),
                    "GRPC Paged Enrollment response cannot be null"
                );
            }
            var items = grpcPagedEnrollmentsResponse
                .Enrollments.Select(c => c.ToEnrollmentResponse())
                .ToList();
            return new PageList<EnrollmentResponse>(
                items,
                grpcPagedEnrollmentsResponse.PageNumber,
                grpcPagedEnrollmentsResponse.PageSize,
                grpcPagedEnrollmentsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request
        public static CreateEnrollmentRequest TocreateEnrollmentRequest(
            this EnrollmentCreateRequest enrollmentCreate
        )
        {
            if (enrollmentCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(enrollmentCreate),
                    "Enrollment create request cannot be null"
                );
            }
            return new CreateEnrollmentRequest
            {
                StudentId = enrollmentCreate.StudentId,
                CourseId = enrollmentCreate.CourseId,
            };
        }

        public static GetEnrollmentsRequest ToGetEnrollmentsRequest(
            this EnrollmentParams enrollmentParams
        )
        {
            if (enrollmentParams == null)
            {
                throw new ArgumentNullException(
                    nameof(enrollmentParams),
                    "Enrollment parameters cannot be null"
                );
            }
            return new GetEnrollmentsRequest
            {
                PageNumber = enrollmentParams.PageNumber,
                PageSize = enrollmentParams.PageSize,
                Search = enrollmentParams.Search ?? string.Empty,
                OrderBy = enrollmentParams.OrderBy ?? string.Empty,
                StudentId = enrollmentParams.StudentId,
                Status = enrollmentParams.Status.HasValue
                    ? (EnrollmentStatus)enrollmentParams.Status.Value
                    : EnrollmentStatus.Unknown,
                CourseId = enrollmentParams.CourseId,
            };
        }
    }
}
