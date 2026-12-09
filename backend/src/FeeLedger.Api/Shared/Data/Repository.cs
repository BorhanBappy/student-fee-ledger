using System.Linq.Expressions;
using FeeLedger.Api.Shared.Domain;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Shared.Data;

public sealed class Repository<TEntity>(AppDbContext db) : IRepository<TEntity> where TEntity : Entity
{
    private readonly DbSet<TEntity> _set = db.Set<TEntity>();

    public IQueryable<TEntity> Query() => _set.AsNoTracking();

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct) =>
        _set.SingleOrDefaultAsync(e => e.Id == id, ct);

    public Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct) =>
        _set.AnyAsync(predicate, ct);

    public void Add(TEntity entity) => _set.Add(entity);

    public void Update(TEntity entity) => _set.Update(entity);

    public void Delete(TEntity entity) => _set.Remove(entity);
}
