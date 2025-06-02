using Classroom.Application.Interfaces;
using Classroom.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Classroom.Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Implementation of IGenericRepository<T>
    /// Perform database operations read, add, update, delete.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ClassroomDbContext _context;

        /// <summary>
        /// Injects a DbContext instance.
        /// </summary>
        /// <param name="context"></param>
        public GenericRepository(ClassroomDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all items in the table asynchronously of type T.
        /// </summary>
        /// <returns>The task result contains a read only list of items of type T.
        /// </returns>
        public async Task<IReadOnlyList<T>> ListAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        /// <summary>
        /// Gets individual item based on its ID asynchronously of type T.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>The task result contains an item with the specified ID</returns>
        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        /// <summary>
        /// Gets an item with a specification asynchronously of type T.
        /// </summary>
        /// <param name="spec"></param>
        /// <returns>The task result contains an item based on a specification</returns>
        public async Task<T> GetEntityWithSpec(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets all item with a specification asynchronously of type T.
        /// </summary>
        /// <param name="spec"></param>
        /// <returns>The task result contains a list of items based on a specification</returns>
        public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).ToListAsync();
        }

        /// <summary>
        /// Counts the number of items with a specification asynchronously of type T.
        /// </summary>
        /// <param name="spec"></param>
        /// <returns>The task result contains an integer as the count of the items</returns>
        public async Task<int> CountAsync(ISpecification<T> spec)
        {
            var query = _context.Set<T>().AsQueryable();

            query = spec.ApplyCriteria(query);

            return await query.CountAsync();
        }

        /// <summary>
        /// Applies specification to an entity.
        /// </summary>
        /// <param name="spec"></param>
        /// <returns>A queryable set of the entity</returns>
        private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
        }

        /// <summary>
        /// Adds new item of type T to the database.
        /// </summary>
        /// <param name="entity"></param>
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        /// <summary>
        /// Deletes an item of type T from the database.
        /// </summary>
        /// <param name="entity"></param>
        public void Delete(T entity)
        {
            _context?.Set<T>().Remove(entity);
        }

        /// <summary>
        /// Tracks the changes of an item in the database, only save when SaveChanges method was called.
        /// </summary>
        /// <param name="entity"></param>
        public void Update(T entity)
        {
            _context.Set<T>().Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        /// <summary>
        /// Save changes of the entries that were affected.
        /// </summary>
        /// <returns>A boolean true if one or more rows affected</returns>
        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }

        public void Attach(T t)
        {
            _context.Set<T>().Attach(t);
        }

        public EntityState GetEntityState(T entity)
        {
            return _context.Entry(entity).State;
        }
    }
}
