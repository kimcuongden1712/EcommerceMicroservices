using Dapper;
using EcommerceMicroservices.IDP.Infrastructure.Domains.Interfaces;
using EcommerceMicroservices.IDP.Infrastructure.Exceptions;
using EcommerceMicroservices.IDP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Linq.Expressions;

namespace EcommerceMicroservices.IDP.Infrastructure.Domains;

public class RepositoryBase<T, K> : IRepositoryBase<T, K>
    where T : EntityBase<K>
{
    private readonly EcommerceIdentityContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;

    public RepositoryBase (EcommerceIdentityContext dbContext,
        IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    #region Query

    public IQueryable<T> FindAll (bool trackChanges = false) =>
        !trackChanges ? _dbContext.Set<T>().AsNoTracking() :
            _dbContext.Set<T>();

    public IQueryable<T> FindAll (bool trackChanges = false,
        params Expression<Func<T, object>>[] includeProperties)
    {
        var items = FindAll(trackChanges);
        items = includeProperties.Aggregate(items, (current, includeProperty) => current.Include(includeProperty));
        return items;
    }

    public IQueryable<T> FindByCondition (Expression<Func<T, bool>> expression,
        bool trackChanges = false)
    => !trackChanges
        ? _dbContext.Set<T>().Where(expression).AsNoTracking()
        : _dbContext.Set<T>().Where(expression);

    public IQueryable<T> FindByCondition (Expression<Func<T, bool>> expression,
        bool trackChanges = false,
        params Expression<Func<T, object>>[] includeProperties)
    {
        var items = FindByCondition(expression, trackChanges);
        items = includeProperties.Aggregate(items, (current, includeProperty) => current.Include(includeProperty));
        return items;
    }

    public Task<T> GetByIdAsync (K id, CancellationToken cancellationToken = default)
        => FindByCondition(x => x.Id.Equals(id)).FirstOrDefaultAsync(cancellationToken);

    public Task<T> GetByIdAsync (K id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includeProperties)
        => FindByCondition(x => x.Id.Equals(id), trackChanges: false, includeProperties)
            .FirstOrDefaultAsync(cancellationToken);

    #endregion

    #region Action

    public async Task<K> CreateAsync (T entity, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<T>().AddAsync(entity, cancellationToken);
        await SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public async Task UpdateAsync (T entity, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Entry(entity).State == EntityState.Unchanged)
            return;

        T exist = await _dbContext.Set<T>().FindAsync(new object?[] { entity.Id }, cancellationToken);
        _dbContext.Entry(exist).CurrentValues.SetValues(entity);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateListAsync (IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _dbContext.Set<T>().AddRangeAsync(entities, cancellationToken);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync (T entity, CancellationToken cancellationToken)
    {
        _dbContext.Set<T>().Remove(entity);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteListAsync (IEnumerable<T> entities, CancellationToken cancellationToken)
    {
        _dbContext.Set<T>().RemoveRange(entities);
        await SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Dapper

    public async Task<IReadOnlyList<TModel>> QueryAsync<TModel> (string sql, object? param,
        CommandType? commandType = CommandType.StoredProcedure, IDbTransaction? transaction = null, int? commandTimeout = 30)
    where TModel : EntityBase<K>
    {
        return (await _dbContext.Connection.QueryAsync<TModel>(sql, param,
                transaction, 30, CommandType.StoredProcedure)).AsList();
    }

    public async Task<TModel> QueryFirstOrDefaultAsync<TModel> (string sql, object? param,
        CommandType? commandType = CommandType.StoredProcedure, IDbTransaction? transaction = null, int? commandTimeout = 30)
        where TModel : EntityBase<K>
    {
        var entity = await _dbContext.Connection.QueryFirstOrDefaultAsync<TModel>(sql, param, transaction, commandTimeout, commandType);
        if (entity == null)
            throw new EntityNotFoundException();
        return entity;
    }

    public async Task<TModel> QuerySingleAsync<TModel> (string sql, object? param,
        CommandType? commandType = CommandType.StoredProcedure, IDbTransaction? transaction = null, int? commandTimeout = 30)
        where TModel : EntityBase<K>
    {
        return await _dbContext.Connection.QuerySingleAsync<TModel>(sql, param, transaction, commandTimeout, commandType);
    }

    public async Task<int> ExecuteAsync (string sql, object? param,
        CommandType? commandType = CommandType.StoredProcedure, IDbTransaction? transaction = null, int? commandTimeout = 30)
    {
        return await _dbContext.Connection.ExecuteAsync(sql, param, transaction, commandTimeout, commandType);
    }

    #endregion Dapper

    public Task<int> SaveChangesAsync (CancellationToken cancellationToken = default) => _unitOfWork.CommitAsync(cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync (CancellationToken cancellationToken = default)
        => _dbContext.Database.BeginTransactionAsync(cancellationToken);

    public async Task EndTransactionAsync (CancellationToken cancellationToken = default)
    {
        await SaveChangesAsync(cancellationToken);
        await _dbContext.Database.CommitTransactionAsync(cancellationToken);
    }

    public Task RollbackTransactionAsync (CancellationToken cancellationToken = default)
        => _dbContext.Database.RollbackTransactionAsync(cancellationToken);
}