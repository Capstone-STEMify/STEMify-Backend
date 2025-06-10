using Contracts.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Infrastructure.Common
{
	/// <summary>
	/// ✅ Complete Specification Evaluator
	/// This class applies all specification features to queries including criteria, includes, sorting, and paging
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public static class SpecificationEvaluator<T> where T : class
	{
		/// <summary>
		/// Applies all specification features to the input query
		/// </summary>
		/// <param name="inputQuery">The base queryable set</param>
		/// <param name="specification">The specification to apply</param>
		/// <returns>A queryable set with all specification features applied</returns>
		public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> specification)
		{
			var query = inputQuery;

			// filtering criteria
			if (specification.Criteria != null)
			{
				query = query.Where(specification.Criteria);
			}

			// Apply includes for navigation properties
			query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));

			// Apply ThenIncludes for nested navigation properties
			query = specification.ThenIncludes.Aggregate(query, (current, thenInclude) => thenInclude(current));

			// Apply ordering
			if (specification.OrderBy != null)
			{
				query = query.OrderBy(specification.OrderBy);
			}
			else if (specification.OrderByDescending != null)
			{
				query = query.OrderByDescending(specification.OrderByDescending);
			}

			// Apply paging (must be after ordering)
			if (specification.IsPagingEnabled)
			{
				query = query.Skip(specification.Skip).Take(specification.Take);
			}

			return query;
		}

		/// <summary>
		/// Gets query for counting purposes (without paging)
		/// </summary>
		/// <param name="inputQuery">The base queryable set</param>
		/// <param name="specification">The specification to apply</param>
		/// <returns>A queryable set for counting</returns>
		public static IQueryable<T> GetQueryForCount(IQueryable<T> inputQuery, ISpecification<T> specification)
		{
			var query = inputQuery;

			// Apply only filtering criteria for counting
			if (specification.Criteria != null)
			{
				query = query.Where(specification.Criteria);
			}

			// Note: No includes, ordering, or paging needed for counting
			return query;
		}
	}
}