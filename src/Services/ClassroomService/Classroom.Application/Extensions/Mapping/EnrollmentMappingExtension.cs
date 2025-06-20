using Classroom.Application.Features.Enrollments.Commands.CreateEnrollment;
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
                ClassroomId = command.ClassroomId,
            };
        }

        // Mapping extension to convert Enrollment entity to EnrollmentModel
        public static EnrollmentModel ToEnrollmentModel(this Enrollment enrollment)
        {
            if (enrollment == null)
                throw new ArgumentNullException(nameof(enrollment));
            return new EnrollmentModel
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId.ToString(),
                ClassroomId = enrollment.ClassroomId,
                EnrolledAt = enrollment.EnrolledAt,
                Status = enrollment.Status.ToString(),
                ClassroomName = enrollment.Classroom.Name,
                CoverImageUrl = enrollment.Classroom.CoverImageUrl,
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

                Status = System.Enum.IsDefined(
                    typeof(Domain.Enums.EnrollmentStatus),
                    (int)request.Status
                )
                    ? (Domain.Enums.EnrollmentStatus?)request.Status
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
                ClassroomId = request.ClassroomId,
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
                ClassroomId = model.ClassroomId,
                EnrolledAt = model.EnrolledAt.ToUtcTimestamp(),
                Status = model.Status,
                ClassroomName = model.ClassroomName,
                CoverImageUrl = model.CoverImageUrl,
            };
        }
    }
}
