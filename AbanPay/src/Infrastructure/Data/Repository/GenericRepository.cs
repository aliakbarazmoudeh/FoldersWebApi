using System.Linq.Expressions;
using AbanPay.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace AbanPay.Infrastructure.Data.Repository;

public class GenericRepository<T>(IApplicationDbContext dbContext) : IGenericRepository<T>
    where T : class
{
    private readonly IApplicationDbContext _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));

    public async Task<T?> GetByIdAsync(int id,CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<T>().FindAsync(id);
    }
    
    public async Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        Func<IQueryable<T>, IIncludableQueryable<T, object?>>? includes = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = _dbContext.Set<T>();
        query = query.Where(predicate);

        if (includes is not null)
            query = includes(query);

        if (orderBy is not null)
            query = orderBy(query);

        return await query.ToListAsync();
    }
    
    public async Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>>? predicate=null, CancellationToken cancellationToken = default)
    {
        IQueryable<T> query = _dbContext.Set<T>();

        if (predicate is not null)
            query = query.Where(predicate);

        return await query.ToListAsync();


    }
    
    public async Task<IReadOnlyList<T>> GetPaginatedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy,
        Func<IQueryable<T>, IIncludableQueryable<T, object?>>? includes,
        CancellationToken cancellationToken = default)
    {
        // Get the base query
        IQueryable<T> query = _dbContext.Set<T>();

        // Apply predicate
        if (predicate is not null)
            query = query.Where(predicate);

        // Apply includes
        if (includes is not null)
            query = includes(query);

        // Apply sorting
        if (orderBy is not null)
            query = orderBy(query);

        // Apply pagination0
        query = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<T?> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _dbContext.Set<T>().AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return entity;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _dbContext.Entry(entity).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }
    }

    public async Task<bool> DeleteAsync(T entity, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }
    }
    
    public async Task<int> CountAsync(CancellationToken cancellationToken = default) => await _dbContext.Set<T>().CountAsync(cancellationToken);
}
