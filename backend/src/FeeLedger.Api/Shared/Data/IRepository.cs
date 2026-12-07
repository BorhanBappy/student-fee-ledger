using System.Linq.Expressions;
using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Shared.Data;

/// <summary>
/// Generic create, read, update and delete. A feature uses only the operations it needs.
/// Nothing is written to the database until IUnitOfWork.SaveChangesAsync is called.
/// </summary>
public interface IRepository<TEntity> where TEntity : Entity
{
    /// <summary>A read-only query, for filtering, joining and projecting with LINQ.</summary>
    IQueryable<TEntity> Query();

    /// <summary>Returns a tracked entity, so changes made to it are saved.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct);

    void Add(TEntity entity);

    void Update(TEntity entity);

    void Delete(TEntity entity);
}
