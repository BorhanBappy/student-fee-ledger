using FeeLedger.Api.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeLedger.Api.Modules.Catalog.Persistence;

public sealed class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses", table => table.HasCheckConstraint("ck_courses_fee", "fee >= 0"));
        builder.Property(c => c.Name).HasMaxLength(Course.NameMaxLength);
    }
}
