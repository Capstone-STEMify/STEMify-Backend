using MediatR;
using Resource.Application.Commands.CurriculumCourse;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.CurriculumCourse
{
    public class CreateCurriculumCourseCommandHandler : IRequestHandler<CreateCurriculumCourseCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        public CreateCurriculumCourseCommandHandler(
            IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(CreateCurriculumCourseCommand request, CancellationToken cancellationToken)
        {
            if((await _unitOfWork.Curriculums.AnyAsync(c => c.Id == request.CurriculumId, cancellationToken)) == false)
            {
                throw new ApplicationException($"Curriculum with ID '{request.CurriculumId}' does not exist.");
            }

            if ((await _unitOfWork.Courses.AnyAsync(c => c.Id == request.CourseId, cancellationToken)) == false)
            {
                throw new ApplicationException($"Course with ID '{request.CourseId}' does not exist.");
            }

            await _unitOfWork.CurriculumCourses.AddAsync(new Domain.Entities.CurriculumCourse
            {
                CurriculumId = request.CurriculumId,
                CourseId = request.CourseId
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
