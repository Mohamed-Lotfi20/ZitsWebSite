using companySystem.Core.Repositories;
using companySystem.EF.Data;
using companyZITS.Core.Consts;
using companyZITS.Core.Models;
using companyZITS.Core.Repositories;
using companyZITS.EF.Data;
using companyZITS.EF.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using EFCore.BulkExtensions;

namespace companyZITS.EF.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        public ApplicationDbContext _context;
        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        #region Get All
        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> criteria)
        {
            return await _context.Set<T>().Where(criteria).ToListAsync();
        }
        public IQueryable<T> GetAllQuery()
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(p => 1 == 1);

            return query;
        }
        #endregion

        #region Get By Id
        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        #endregion

        #region Any
        public bool Any(Expression<Func<T, bool>> predicate)
        {
            return _context.Set<T>().Any(predicate);
        }
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().AnyAsync(predicate);
        }
        #endregion

        #region Find
        public T Find(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return query.SingleOrDefault(criteria);
        }
        public async Task<T> FindAsync(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.FirstOrDefaultAsync(criteria);
        }
        public async Task<T> FindFirstAsync(string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.FirstOrDefaultAsync();
        }
        public async Task<T> FindLastAsync(Expression<Func<T, object>> orderBy, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>().OrderBy(orderBy);

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.LastOrDefaultAsync();
        }
        #endregion

        #region CountWhere
        public int CountWhere(Expression<Func<T, bool>> criteria)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(criteria);

            return query.Count();
        }
        #endregion

        #region Find All
        public IEnumerable<T> FindAll(int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>();

            if (skip != 0)
                query = query.Skip(skip);

            if (take != 0)
                query = query.Take(take);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                {
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
                }
            }
            return query.ToList();
        }

        public IEnumerable<T> FindAll(int take, int skip, Expression<Func<T, bool>> criteria, string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (skip != 0)
                query = query.Skip(skip);

            if (take != 0)
                query = query.Take(take);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                {
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
                }
            }

            return query.ToList();
        }

        public async Task<IEnumerable<T>> FindAllAsync(int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>();

            if (skip != 0)
                query = query.Skip(skip);

            if (take != 0)
                query = query.Take(take);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                {
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
                }
            }

            return await query.ToListAsync();
        }
       
        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.Where(criteria).ToListAsync();
        }
      
        public IQueryable<T> FindAllQueryable(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return query.Where(criteria);
        }

        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int take, int skip)
        {
            return await _context.Set<T>().Where(criteria).Skip(skip).Take(take).ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int? take, int? skip, Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(orderBy);
                else
                    query = query.OrderByDescending(orderBy);
            }

            return await query.ToListAsync();
        }
        
        public async Task<IQueryable<T>> FindAllAsync(string orderBy = null, string orderByDirection = "ASC")
        {
            IQueryable<T> query = _context.Set<T>();

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return (IQueryable<T>)await query.ToListAsync();
        }
        
        public async Task<IQueryable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int take, int skip, string orderBy = null, string orderByDirection = "ASC")
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (take != 0)
                query = query.Take(take);

            if (skip != 0)
                query = query.Skip(skip);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return (IQueryable<T>)await query.ToListAsync();
        }
     
        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return query.Where(criteria).ToList();
        }
 
        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take)
        {
            return _context.Set<T>().Where(criteria).Skip(skip ?? 0).Take(take ?? 50).ToList();
        }
    
        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take, Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(orderBy);
                else
                    query = query.OrderByDescending(orderBy);
            }

            return query.ToList();
        }
        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take,
            string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return query.ToList();
        }
        public IQueryable<T> FindAllQuery(Expression<Func<T, bool>> criteria, int? skip, int? take,
          string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return query;
        }

        public async Task<IQueryable<T>> FindAllQueryAsync(Expression<Func<T, bool>> criteria, int? skip, int? take,
        string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return query;
        }
        #endregion

        #region Add
        public T Add(T entity)
        {
            _context.Set<T>().Add(entity);
            return entity;
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            return entity;
        }

        public IEnumerable<T> AddRange(IEnumerable<T> entities)
        {
            _context.Set<T>().AddRange(entities);
            return entities;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
            return entities;
        }
        #endregion

        #region Update
        public T Update(T entity)
        {
            _context.Update(entity);
            return entity;
        }
        public IEnumerable<T> UpdateRange(IEnumerable<T> entities)
        {
            _context.Set<T>().UpdateRange(entities);
            return entities;
        }
        public async Task BulkUpdateAsync(
            Expression<Func<T, bool>> predicate,
            Action<T> updateAction)
        {
            var entities = await _context.Set<T>().Where(predicate).ToListAsync();
            if (!entities.Any())
                return;

            foreach (var entity in entities)
            {
                updateAction(entity);
            }

            await _context.BulkUpdateAsync(entities);
        }
        #endregion

        #region Delete
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            _context.Set<T>().RemoveRange(entities);
        }
        public async Task<int> DeleteWhereAsync(Expression<Func<T, bool>> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate), "DeleteWhereAsync requires a condition.");
            return await _context.Set<T>().Where(predicate).ExecuteDeleteAsync();
        }
        #endregion

        #region Attach
        public void Attach(T entity)
        {
            _context.Set<T>().Attach(entity);
        }

        public void AttachRange(IEnumerable<T> entities)
        {
            _context.Set<T>().AttachRange(entities);
        }
        #endregion

        #region Count
        public int Count()
        {
            return _context.Set<T>().Count();
        }

        public int Count(Expression<Func<T, bool>> criteria)
        {
            return _context.Set<T>().Count(criteria);
        }

        public async Task<int> CountAsync()
        {
            return await _context.Set<T>().CountAsync();
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> criteria)
        {
            return await _context.Set<T>().CountAsync(criteria);
        }
        #endregion
    }
}

namespace companySystem.EF.Repositories
{
    public class BaseRepositorySystem<T> : IBaseRepositorySystem<T> where T : class
    {


        /// <summary>
        public AppDbContext _context;
        public BaseRepositorySystem(AppDbContext context)
        {
            _context = context;
        }
        /// </summary>


        public IEnumerable<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public T Find(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return query.SingleOrDefault(criteria);
        }

        public async Task<T> FindAsync(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.FirstOrDefaultAsync(criteria);
        }

        public async Task<T> FindFirstAsync(string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.FirstOrDefaultAsync();
        }

        public async Task<T> FindLastAsync(Expression<Func<T, object>> orderBy, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>().OrderBy(orderBy);

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.LastOrDefaultAsync();
        }

        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return query.Where(criteria).ToList();
        }

        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take)
        {
            return _context.Set<T>().Where(criteria).Skip(skip ?? 0).Take(take ?? 50).ToList();
        }

        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take,
            Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(orderBy);
                else
                    query = query.OrderByDescending(orderBy);
            }

            return query.ToList();
        }

        public IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take,
            string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return query.ToList();
        }

        public IQueryable<T> FindAllQuery(Expression<Func<T, bool>> criteria, int? skip, int? take,
          string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(criteria);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return query;
        }

        public int CountWhere(Expression<Func<T, bool>> criteria)
        {
            IQueryable<T> query = _context.Set<T>().AsNoTracking().Where(criteria);

            return query.Count();
        }
        public IQueryable<T> GetAllQuery()
        {
            return _context.Set<T>()
                .AsNoTracking();
        }
        public IEnumerable<T> FindAll(int take, int skip,
        string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>();

            if (skip != 0)
                query = query.Skip(skip);

            if (take != 0)
                query = query.Take(take);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                {
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
                }
            }

            return query.ToList();
        }

        public IEnumerable<T> FindAll(int take, int skip, Expression<Func<T, bool>> criteria,
            string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (skip != 0)
                query = query.Skip(skip);

            if (take != 0)
                query = query.Take(take);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                {
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
                }
            }

            return query.ToList();
        }

        public async Task<IEnumerable<T>> FindAllAsync(int take, int skip,
               string orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>();

            if (skip != 0)
                query = query.Skip(skip);

            if (take != 0)
                query = query.Take(take);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                {
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
                }
            }

            return await query.ToListAsync();
        }
        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, string[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (includes != null)
                foreach (var include in includes)
                    query = query.Include(include);

            return await query.Where(criteria).ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int take, int skip)
        {
            return await _context.Set<T>().Where(criteria).Skip(skip).Take(take).ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int? take, int? skip,
            Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending)
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (take.HasValue)
                query = query.Take(take.Value);

            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(orderBy);
                else
                    query = query.OrderByDescending(orderBy);
            }

            return await query.ToListAsync();
        }

        public async Task<IQueryable<T>> FindAllAsync(string orderBy = null, string orderByDirection = "ASC")
        {
            IQueryable<T> query = _context.Set<T>();

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return (IQueryable<T>)await query.ToListAsync();
        }

        public async Task<IQueryable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int take, int skip, string orderBy = null, string orderByDirection = "ASC")
        {
            IQueryable<T> query = _context.Set<T>().Where(criteria);

            if (take != 0)
                query = query.Take(take);

            if (skip != 0)
                query = query.Skip(skip);

            if (orderBy != null)
            {
                if (orderByDirection == OrderBy.Ascending)
                    query = query.OrderBy(ConvertToExpression.Lambda<T>(orderBy));
                else
                    query = query.OrderByDescending(ConvertToExpression.Lambda<T>(orderBy));
            }

            return (IQueryable<T>)await query.ToListAsync();
        }

        public T Add(T entity)
        {
            _context.Set<T>().Add(entity);
            return entity;
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            return entity;
        }

        public IEnumerable<T> AddRange(IEnumerable<T> entities)
        {
            _context.Set<T>().AddRange(entities);
            return entities;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
            return entities;
        }

        public T Update(T entity)
        {
            _context.Update(entity);
            return entity;
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            _context.Set<T>().RemoveRange(entities);
        }

        public void Attach(T entity)
        {
            _context.Set<T>().Attach(entity);
        }

        public void AttachRange(IEnumerable<T> entities)
        {
            _context.Set<T>().AttachRange(entities);
        }

        public int Count()
        {
            return _context.Set<T>().Count();
        }

        public int Count(Expression<Func<T, bool>> criteria)
        {
            return _context.Set<T>().Count(criteria);
        }

        public async Task<int> CountAsync()
        {
            return await _context.Set<T>().CountAsync();
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>> criteria)
        {
            return await _context.Set<T>().CountAsync(criteria);
        }




    }
}
