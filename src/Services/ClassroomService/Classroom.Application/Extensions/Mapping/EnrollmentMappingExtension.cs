using Classroom.Application.Features.Enrollments.Commands.CreateEnrollment;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.Enrollments;
using Classroom.Domain.Entities;
using Shared.Helper;
using Shared.Protos.Enrollment;

namespace Classroom.Application.Extensions.Mapping
{
    public static class EnrollmentMappingExtension
    {
        // Mapping extension to convert CreateEnrollmentCommand to Enrollment entity
        public static Enrollment ToEnrollmentEntity(this CreateEnrollmentCommand command)
        {
            if (command == null)
                throw new ArgumentNullException(nameof(command));
            return new Enrollment
            {
                StudentId = command.StudentId,
                CourseId = command.CourseId,
            };
        }

        // Mapping extension to convert Enrollment entity to EnrollmentModel
        public static EnrollmentModel ToEnrollmentModel(this Enrollment enrollment, CourseModel? course)
        {
            if (enrollment == null)
                throw new ArgumentNullException(nameof(enrollment));
            return new EnrollmentModel
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId.ToString(),
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt,
                CompletedAt = enrollment.CompletedAt,
                Status = enrollment.Status.ToString(),
                CourseTitle = course?.Title ?? String.Empty,
                CoverImageUrl = course?.ImageUrl,
                Description = course?.Description ,
                Duration = course?.Duration ?? 0,
                AgeRangeLabel = course?.AgeRangeLabel ?? String.Empty,
            };
        }

        // Mapping extension to convert Grpc request to domain params
        public static EnrollmentParams ToEnrollmentParams(this GetEnrollmentsRequest request)
        {
            return new EnrollmentParams
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                OrderBy = request.OrderBy,
                StudentId =
                    string.IsNullOrWhiteSpace(request.StudentId) ? null
                    : Guid.TryParse(request.StudentId, out var guid) ? guid
                    : throw new FormatException("StudentId is not a valid GUID"),
                CourseId = request.CourseId,
                Status = Enum.IsDefined(
                    typeof(Shared.Enums.EnrollmentStatus),
                    (int)request.Status
                )
                    ? (Shared.Enums.EnrollmentStatus?)request.Status
                    : null,
            };
        }

        // mapping extension to convert CreateEnrollmentRequest to CreateEnrollmentCommand
        public static CreateEnrollmentCommand ToCreatEnrollmentCommand(
            this CreateEnrollmentRequest request
        )
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));
            return new CreateEnrollmentCommand
            {
                StudentId = Guid.Parse(request.StudentId),
                CourseId = request.CourseId,
            };
        }

        // Mapping extension to convert EnrollmentModel to Grpc model
        public static GrpcEnrollmentModel ToGrpcEnrollmentModel(this EnrollmentModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            return new GrpcEnrollmentModel
            {
                Id = model.Id,
                StudentId = model.StudentId.ToString(),
                CourseId = model.CourseId,
                EnrolledAt = model.EnrolledAt.ToUtcTimestamp(),
                CompletedAt = model.CompletedAt?.ToUtcTimestamp(),
                Status = model.Status,
                CourseTitle = model.CourseTitle,
                CoverImageUrl = model.CoverImageUrl,
                Description = model.Description,
                Duration = model.Duration,
                AgeRangeLabel = model.AgeRangeLabel,
            };
        }
    }
}
