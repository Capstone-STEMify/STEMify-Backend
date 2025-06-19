using Contracts.Abstractions.Persistence.EfCore;
using Resource.Application.Common.Interfaces.Repositories;

namespace Resource.Application.Common.Interfaces
{
    public interface IResourceUnitOfWork : IEfUnitOfWork
    {
        ICategoryRepository Categories { get; }
        IAgeRangeRepository AgeRanges { get; }
        ICourseRepository Courses { get; }
        ISkillRepository Skills { get; }
        IStandardRepository Standards { get; }
        IAnswerRepository Answers { get; }
        ILessonRepository Lessons { get; }
        ISectionRepository Sections { get; }
        IContentRepository Contents { get; }
        IQuizRepository Quizzes { get; }
        IQuestionRepository Questions { get; }
    }
}
