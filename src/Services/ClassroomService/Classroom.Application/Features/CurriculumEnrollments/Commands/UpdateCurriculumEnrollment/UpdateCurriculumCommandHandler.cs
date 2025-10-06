using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using Contracts.Abstractions.Persistence;
using MediatR;
using Shared.Exceptions;

namespace Classroom.Application.Features.CurriculumEnrollments.Commands.UpdateCurriculumEnrollment
{
    public class UpdateCurriculumEnrollmentCommandHandler
        : IRequestHandler<UpdateCurriculumEnrollmentCommand, CurriculumEnrollmentModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ICourseCacheService _courseCache;
        private readonly ICurriculumCacheService _curriculumCache;

        public UpdateCurriculumEnrollmentCommandHandler(
            IClassroomUnitOfWork unitOfWork, 
            ICourseCacheService courseCache,
            ICurriculumCacheService curriculumCache)
        {
            _unitOfWork = unitOfWork;
            _courseCache = courseCache;
            _curriculumCache = curriculumCache;
        }

        public async Task<CurriculumEnrollmentModel> Handle(UpdateCurriculumEnrollmentCommand request, CancellationToken cancellationToken)
        {
            // Lấy curriculum enrollment
            var enrollment = await _unitOfWork.CurriculumEnrollments.FindByIdAsync(request.Id, cancellationToken);
            if (enrollment == null)
            {
                throw new NotFoundException($"Enrollment with ID {request.Id} not found.");
            }

            var curriculum = await _curriculumCache.GetByIdAsync(request.CurriculumId, cancellationToken)
                ?? throw new InvalidOperationException("Curriculum not found.");

            // Update status curriculum enrollment
            enrollment.Status = request.Status;
            await _unitOfWork.CurriculumEnrollments.UpdateAsync(enrollment, cancellationToken);

            // Nếu là InProgress thì update course enrollment đầu tiên
            if (request.Status == EnrollmentStatus.InProgress)
            {
                var firstCourse = curriculum.Courses.OrderBy(c => c.OrderIndex).FirstOrDefault();

                if (firstCourse != null)
                {
                    var courseEnrollment = await _unitOfWork.CourseEnrollments.FindOneAsync(
                        e => e.StudentId == enrollment.StudentId && e.CourseId == firstCourse.Id,
                        cancellationToken);

                    if (courseEnrollment != null && courseEnrollment.Status != EnrollmentStatus.Dropped)
                    {
                        courseEnrollment.Status = EnrollmentStatus.InProgress;
                        await _unitOfWork.CourseEnrollments.UpdateAsync(courseEnrollment, cancellationToken);
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return enrollment.ToEnrollmentModel(curriculum);
        }
    }

}
