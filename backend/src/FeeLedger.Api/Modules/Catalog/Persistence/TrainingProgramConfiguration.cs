using FeeLedger.Api.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeLedger.Api.Modules.Catalog.Persistence;

public sealed class TrainingProgramConfiguration : IEntityTypeConfiguration<TrainingProgram>
{
    public void Configure(EntityTypeBuilder<TrainingProgram> builder)
    {
        builder.ToTable("programs");
        builder.Property(p => p.Name).HasMaxLength(TrainingProgram.NameMaxLength);
        builder.HasMany(p => p.Courses).WithOne().HasForeignKey(c => c.ProgramId);
    }
}
