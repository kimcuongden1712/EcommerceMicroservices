using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Linq.Expressions;

namespace EcommerceMicroservices.IDP.Infrastructure.Domains.Interfaces;

public interface IRepositoryBase<T, K>
    where T : EntityBase<K>
{
    #region Query

    IQueryable<T> FindAll (bool trackChanges = false);
    IQueryable<T> FindAll (bool trackChanges = false, params Expression<Func<T, object>>[] includeProperties);
    IQueryable<T> FindByCondition (Expression<Func<T, bool>> expression, bool trackChanges = false);

    IQueryable<T> FindByCondition (Expression<Func<T, bool>> expression, bool trackChanges = false,
        params Expression<Func<T, object>>[] includeProperties);

    Task<T?> GetByIdAsync (K id, CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync (K id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includeProperties);

    #endregion

    #region Action

    Task<K> CreateAsync (T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync (T entity, CancellationToken cancellationToken = default);
    Task UpdateListAsync (IEnumerable<T> entities, CancellationToken cancellationToken = default);
    Task DeleteAsync (T entity, CancellationToken cancellationToken = default);
    Task DeleteListAsync (IEnumerable<T> entities, CancellationToken cancellationToken = default);
    #endregion

    #region Dapper

    Task<IReadOnlyList<TModel>> QueryAsync<TModel> (string sql, object? param,
        CommandType? commandType, IDbTransaction? transaction, int? commandTimeout) where TModel : EntityBase<K>;

    Task<TModel> QueryFirstOrDefaultAsync<TModel> (string sql, object? param,
        CommandType? commandType, IDbTransaction? transaction, int? commandTimeout) where TModel : EntityBase<K>;

    Task<TModel> QuerySingleAsync<TModel> (string sql, object? param,
        CommandType? commandType, IDbTransaction? transaction, int? commandTimeout) where TModel : EntityBase<K>;

    Task<int> ExecuteAsync (string sql, object? param,
        CommandType? commandType, IDbTransaction? transaction, int? commandTimeout);

    #endregion Dapper

    Task<int> SaveChangesAsync (CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync (CancellationToken cancellationToken = default);
    Task EndTransactionAsync (CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync (CancellationToken cancellationToken = default);
}