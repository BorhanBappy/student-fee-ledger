namespace FeeLedger.Api.Shared.Data;

/// <summary>Saves everything the repositories collected, in one transaction.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
