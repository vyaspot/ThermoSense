using Microsoft.EntityFrameworkCore;

using System.Linq.Expressions;

using ThermoSense.Models;

namespace ThermoSense.Services.DbService;

public class EntityService<T, TDbContext>(TDbContext context) : IEntityService<T> where T : class where TDbContext : DbContext
{
    protected readonly TDbContext _context = context ?? throw new ArgumentNullException(nameof(context));
    internal readonly DbSet<T> _dbSet = context.Set<T>();

    public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public async Task AddRangeAsync(IEnumerable<T> entities) => await _dbSet.AddRangeAsync(entities);

    public IQueryable<T> AsQueryable()
        => _dbSet.AsQueryable();

    public async Task DeleteAsync(params object[] id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity), "Entity not found");
        }

        _dbSet.Remove(entity);
    }

    public Task DeleteAsync(T entity)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
        {
            _dbSet.Attach(entity);
        }

        _dbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<T?> FindAsync(
        Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes)
    {
        var query = AsQueryable();
        query = includes.Aggregate(query, (current, include) => current.Include(include));
        return await query.FirstOrDefaultAsync(predicate);
    }

    public async Task<IEnumerable<T>?> GetAllAsync()
        => await AsQueryable().ToListAsync();

    public async Task<IEnumerable<T>?> GetAllAsync(
        Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes)
    {
        var query = AsQueryable();
        query = includes.Aggregate(query, (current, include) => current.Include(include));
        return await query.Where(predicate).ToListAsync();
    }

    public async Task<T?> GetByIdAsync(params object[] id) => await _dbSet.FindAsync(id);

    public async Task<PagedList<T>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        params Expression<Func<T, object>>[] includes)
    {
        var query = AsQueryable();
        query = includes.Aggregate(query, (current, include) => current.Include(include));

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        if (orderBy != null)
        {
            query = orderBy(query);
        }

        var totalItemCount = await query.CountAsync();
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedList<T>
        {
            Items = items,
            TotalItemCount = totalItemCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
        };
    }

    public Task UpdateAsync(T entity)
    {
        var entry = _context.Entry(entity);

        if (entry.State == EntityState.Detached)
        {
            _dbSet.Attach(entity);
        }

        entry.State = EntityState.Modified;

        return Task.CompletedTask;
    }

    
}
