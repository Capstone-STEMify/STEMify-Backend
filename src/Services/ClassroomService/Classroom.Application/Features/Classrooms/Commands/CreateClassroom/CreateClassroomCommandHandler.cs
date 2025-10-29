using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandHandler
        : IRequestHandler<CreateClassroomCommand, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICurriculumCacheService _curriculumCache;
        public CreateClassroomCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            ICurriculumCacheService curriculumCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _curriculumCache = curriculumCache ?? throw new ArgumentNullException(nameof(curriculumCache));
        }

        public async Task<ClassroomModel> Handle(
            CreateClassroomCommand request,
            CancellationToken cancellationToken
        )
        {
            // Validate and fetch external resources if needed
            // get teacher from cache, if not found in cache, it will call gRPC to identity service
            var teacher = await _userCache.GetByIdAsync(request.TeacherId, cancellationToken);
            var curriculum = await _curriculumCache.GetByIdAsync(request.CurriculumId, cancellationToken);

            // Convert the CreateClassroomModel to a Classroom entity
            var classroomEntity = request.ToClassroomEntity();

            // generate class code
            classroomEntity.ClassCode = GenerateClassCode(classroomEntity.Name);

            // Add classroom entity
            await _unitOfWork.Classrooms.AddAsync(classroomEntity, cancellationToken);

            // save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            // Map the Classroom entity to ClassroomModel
            var classroomModel = classroomEntity.ToClassroomModel();
            classroomModel.Teacher = teacher;
            classroomModel.Curriculum = curriculum;

            return classroomModel;
        }

        /// <summary>
        /// Generates a unique class code based on the initials of the class name
        /// and the current UTC timestamp (to the second).
        /// </summary>
        private string GenerateClassCode(string className)
        {
            var random = Guid.NewGuid().ToString("N")[..4].ToUpper(); // 4 ký tự đầu từ GUID
            var code = $"C{DateTime.UtcNow:ddMMyy}-{random}";

            return code;
        }
    }
}
