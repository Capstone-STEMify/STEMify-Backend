using System.Linq.Expressions;

namespace Classroom.Application.Interfaces
{
    /// <summary>
    /// Custom specifications for entities.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ISpecification<T>
    {
        Expression<Func<T, bool>> Criteria { get; }
        List<Expression<Func<T, object>>> Includes { get; }
        IQueryable<T> ApplyCriteria(IQueryable<T> query);
        Expression<Func<T, object>> OrderBy { get; }
        Expression<Func<T, object>> OrderByDescending { get; }
        int Take { get; }
        int Skip { get; }
        bool IsPagingEnabled { get; }
    }
}
