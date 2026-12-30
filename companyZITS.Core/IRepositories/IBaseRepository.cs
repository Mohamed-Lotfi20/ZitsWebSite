using companyZITS.Core.Consts;
using companyZITS.Core.Models;
using System.Linq.Expressions;

namespace companyZITS.Core.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        T GetById(int id);
        Task<T> GetByIdAsync(int id);

        bool Any(Expression<Func<T, bool>> predicate);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        IEnumerable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> criteria);


        T Find(Expression<Func<T, bool>> criteria, string[] includes = null);
        Task<T> FindAsync(Expression<Func<T, bool>> criteria, string[] includes = null);
        Task<T> FindFirstAsync(string[] includes = null);
        Task<T> FindLastAsync(Expression<Func<T, object>> orderBy, string[] includes = null);

        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, string[] includes = null);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take, Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take, string orderBy = null, string orderByDirection = OrderBy.Ascending);
        IQueryable<T> FindAllQuery(Expression<Func<T, bool>> criteria, int? skip, int? take,
            string orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IQueryable<T>> FindAllQueryAsync(Expression<Func<T, bool>> criteria, int? skip, int? take,
            string orderBy = null, string orderByDirection = OrderBy.Ascending);
        int CountWhere(Expression<Func<T, bool>> criteria);
        IQueryable<T> GetAllQuery();
        IEnumerable<T> FindAll(int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, string[] includes = null);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int skip, int take);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int? skip, int? take, Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IEnumerable<T>> FindAllAsync(int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IQueryable<T>> FindAllAsync(string orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IQueryable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending);
        IQueryable<T> FindAllQueryable(Expression<Func<T, bool>> criteria, string[] includes = null);
        T Add(T entity);
        Task<T> AddAsync(T entity);

        IEnumerable<T> AddRange(IEnumerable<T> entities);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        Task BulkUpdateAsync(Expression<Func<T, bool>> predicate, Action<T> updateAction);
        T Update(T entity);
        IEnumerable<T> UpdateRange(IEnumerable<T> entities);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);
        Task<int> DeleteWhereAsync(Expression<Func<T, bool>> predicate);
        void Attach(T entity);
        void AttachRange(IEnumerable<T> entities);

        int Count();
        Task<int> CountAsync();

        int Count(Expression<Func<T, bool>> criteria);
        Task<int> CountAsync(Expression<Func<T, bool>> criteria);
    }

}

namespace companySystem.Core.Repositories
{
    public interface IBaseRepositorySystem<T> where T : class
    {
        T GetById(int id);
        Task<T> GetByIdAsync(int id);

        IEnumerable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync();


        T Find(Expression<Func<T, bool>> criteria, string[] includes = null);
        Task<T> FindAsync(Expression<Func<T, bool>> criteria, string[] includes = null);
        Task<T> FindFirstAsync(string[] includes = null);
        Task<T> FindLastAsync(Expression<Func<T, object>> orderBy, string[] includes = null);

        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, string[] includes = null);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take, Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending);
        IEnumerable<T> FindAll(Expression<Func<T, bool>> criteria, int? skip, int? take, string orderBy = null, string orderByDirection = OrderBy.Ascending);
        IQueryable<T> FindAllQuery(Expression<Func<T, bool>> criteria, int? skip, int? take,
            string orderBy = null, string orderByDirection = OrderBy.Ascending);
        int CountWhere(Expression<Func<T, bool>> criteria);
        IQueryable<T> GetAllQuery();
        IEnumerable<T> FindAll(int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, string[] includes = null);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int skip, int take);
        Task<IEnumerable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int? skip, int? take, Expression<Func<T, object>> orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IEnumerable<T>> FindAllAsync(int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IQueryable<T>> FindAllAsync(string orderBy = null, string orderByDirection = OrderBy.Ascending);
        Task<IQueryable<T>> FindAllAsync(Expression<Func<T, bool>> criteria, int take, int skip, string orderBy = null, string orderByDirection = OrderBy.Ascending);

        T Add(T entity);
        Task<T> AddAsync(T entity);

        IEnumerable<T> AddRange(IEnumerable<T> entities);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);

        T Update(T entity);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);

        void Attach(T entity);
        void AttachRange(IEnumerable<T> entities);

        int Count();
        Task<int> CountAsync();

        int Count(Expression<Func<T, bool>> criteria);
        Task<int> CountAsync(Expression<Func<T, bool>> criteria);
    }
}
