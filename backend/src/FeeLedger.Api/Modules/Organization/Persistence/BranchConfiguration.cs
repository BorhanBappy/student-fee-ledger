using FeeLedger.Api.Modules.Organization.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeLedger.Api.Modules.Organization.Persistence;

public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public const string CodeSequence = "branch_code_seq";

    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("branches");
        builder.Property(b => b.Name).HasMaxLength(Branch.NameMaxLength);
        builder.Property(b => b.Code).HasMaxLength(3).IsFixedLength();
        builder.HasIndex(b => b.Code).IsUnique();

        // A code has three digits, so the sequence stops at 999.
        // The case-insensitive unique index on the name is created in the migration.
        builder.Metadata.Model.AddSequence(CodeSequence).MaxValue = 999;
    }
}
