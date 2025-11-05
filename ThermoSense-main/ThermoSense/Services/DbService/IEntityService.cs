using System.Linq.Expressions;

using ThermoSense.Models;

namespace ThermoSense.Services.DbService;

public interface IEntityService<T> where T : class
{
    Task<T?> GetByIdAsync(params object[] id);
    Task<IEnumerable<T>?> GetAllAsync();

    Task<IEnumerable<T>?> GetAllAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

    Task<T?> FindAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] includes);

    IQueryable<T> AsQueryable();
    Task AddAsync(T entity);
    Task AddRangeAsync(IEnumerable<T> entities);
    Task UpdateAsync(T entity);
    Task DeleteAsync(params object[] id);
    Task DeleteAsync(T entity);

    Task<PagedList<T>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includes);
}
