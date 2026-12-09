using System.Text.RegularExpressions;
using FeeLedger.Api.Shared.Domain;
using Microsoft.EntityFrameworkCore;

namespace FeeLedger.Api.Shared.Data;

/// <summary>
/// The single DbContext of the application. Each module describes its own tables in an
/// IEntityTypeConfiguration class, which is picked up from this assembly.
/// </summary>
public sealed partial class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IUnitOfWork
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // PostgreSQL folds unquoted names to lower case, so use snake_case column names.
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.Name));
            }

            // The application creates the ids itself, the database must not.
            if (typeof(Entity).IsAssignableFrom(entity.ClrType))
            {
                modelBuilder.Entity(entity.ClrType).Property(nameof(Entity.Id)).ValueGeneratedNever();
            }
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        if (ChangeTracker.Entries<IAppendOnly>().Any(e => e.State is EntityState.Modified or EntityState.Deleted))
        {
            throw new InvalidOperationException("Financial records cannot be changed or deleted.");
        }

        foreach (var entry in ChangeTracker.Entries<Entity>().Where(e => e.State == EntityState.Modified))
        {
            entry.Entity.MarkUpdated();
        }

        return base.SaveChangesAsync(ct);
    }

    private static string ToSnakeCase(string name) => WordBoundary().Replace(name, "_").ToLowerInvariant();

    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])")]
    private static partial Regex WordBoundary();
}
