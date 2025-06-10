using System.Linq.Expressions;
using Contracts.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Common
{
    /// <summary>
    /// Complete Implementation of ISpecification<T>
    /// Base specification for entities, including sorting, paging and other criteria.
    /// Follows Specification Pattern best practices.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseSpecification<T> : ISpecification<T> where T : class
    {
        public BaseSpecification() { }

        /// <summary>
        /// Passes the criteria to construct a specification with specific conditions.
        /// </summary>
        /// <param name="criteria">The filtering expression</param>
        public BaseSpecification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }

        #region Core Specification Properties

        /// <summary>
        /// The conditions or criteria to get an entity or entities.
        /// </summary>
        public Expression<Func<T, bool>>? Criteria { get; }

        /// <summary>
        /// The list of Include expressions for navigation properties.
        /// </summary>
        public List<Expression<Func<T, object>>> Includes { get; } = new List<Expression<Func<T, object>>>();

        /// <summary>
        /// The list of custom include queries for nested include entities (ThenInclude)
        /// </summary>
        public List<Func<IQueryable<T>, IIncludableQueryable<T, object>>> ThenIncludes { get; } = new List<Func<IQueryable<T>, IIncludableQueryable<T, object>>>();

        #endregion

        #region Sorting Properties

        /// <summary>
        /// Used for sorting ascendingly
        /// </summary>
        public Expression<Func<T, object>>? OrderBy { get; private set; }

        /// <summary>
        /// Used for sorting descendingly
        /// </summary>
        public Expression<Func<T, object>>? OrderByDescending { get; private set; }

        #endregion

        #region Paging Properties

        /// <summary>
        /// The number of items in a page.
        /// </summary>
        public int Take { get; private set; }

        /// <summary>
        /// The number of items to skip to get to a page.
        /// </summary>
        public int Skip { get; private set; }

        /// <summary>
        /// Allows or prevents an entity to have pagination.
        /// </summary>
        public bool IsPagingEnabled { get; private set; }

        #endregion

        #region Additional Properties (for future extensibility)

        /// <summary>
        /// Expression for GroupBy (optional feature)
        /// </summary>
        public Expression<Func<T, object>>? GroupBy { get; private set; }

        /// <summary>
        /// Expression for custom Select / projection (optional feature)
        /// </summary>
        public Expression<Func<T, object>>? Select { get; private set; }

        #endregion

        #region Protected Methods for Building Specifications

        /// <summary>
        /// Adds Include expression to the Includes list
        /// </summary>
        /// <param name="includeExpression">Navigation property expression</param>
        protected void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        /// <summary>
        /// Add Include and ThenInclude expression to the ThenIncludes list
        /// </summary>
        /// <param name="thenIncludeExpression">Complex include expression</param>
        protected void AddThenInclude(Func<IQueryable<T>, IIncludableQueryable<T, object>> thenIncludeExpression)
        {
            ThenIncludes.Add(thenIncludeExpression);
        }

        /// <summary>
        /// Assigns the sorting ascendingly expression.
        /// </summary>
        /// <param name="orderByExpression">Sort expression</param>
        protected void AddOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }

        /// <summary>
        /// Assigns the sorting descendingly expression.
        /// </summary>
        /// <param name="orderByDescExpression">Sort descending expression</param>
        protected void AddOrderByDescending(Expression<Func<T, object>> orderByDescExpression)
        {
            OrderByDescending = orderByDescExpression;
        }

        /// <summary>
        /// Applies paging to the entity.
        /// The skip params skips a specified number of items to get to a page (PageSize * (PageIndex - 1)).
        /// The take params takes a specified number of items in a page (Page Size).
        /// </summary>
        /// <param name="skip">Number of items to skip</param>
        /// <param name="take">Number of items to take</param>
        protected void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }

        /// <summary>
        /// Method to set GroupBy (optional feature)
        /// </summary>
        protected void AddGroupBy(Expression<Func<T, object>> groupByExpression)
        {
            GroupBy = groupByExpression;
        }

        /// <summary>
        /// Method to set Select projection (optional feature)
        /// </summary>
        protected void AddSelect(Expression<Func<T, object>> selectExpression)
        {
            Select = selectExpression;
        }

        /// <summary>
        /// Helper method for parsing enum status values safely
        /// </summary>
        protected static E? ParseStatus<E>(string status) where E : struct, Enum
        {
            if (Enum.TryParse<E>(status, true, out var result))
            {
                return result;
            }

            return null;
        }

        #endregion

        #region ✅ Core ApplyCriteria Method

        /// <summary>
        /// ⚠️  IMPORTANT: This method only applies criteria and includes.
        /// For full specification features (sorting, paging), use SpecificationEvaluator<T>.GetQuery()
        /// This method is kept for backward compatibility and simple scenarios.
        /// </summary>
        /// <param name="query">Input queryable</param>
        /// <returns>Query with criteria and includes applied</returns>
        public virtual IQueryable<T> ApplyCriteria(IQueryable<T> query)
        {
            if (Criteria != null)
                query = query.Where(Criteria);

            // Apply includes
            query = Includes.Aggregate(query, (current, include) => current.Include(include));

            // Apply ThenIncludes
            query = ThenIncludes.Aggregate(query, (current, thenInclude) => thenInclude(current));

            // ⚠️  NOTE: Sorting and paging are NOT applied here
            // Use SpecificationEvaluator<T>.GetQuery() for complete feature support

            return query;
        }

        #endregion
    }
}
