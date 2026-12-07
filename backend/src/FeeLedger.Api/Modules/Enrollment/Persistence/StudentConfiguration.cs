using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using FeeLedger.Api.Modules.Organization.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeLedger.Api.Modules.Enrollment.Persistence;

public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("students", table => table.HasCheckConstraint(
            "ck_students_discount_percent", "discount_percent >= 0 AND discount_percent <= 100"));

        builder.Property(s => s.Name).HasMaxLength(Student.NameMaxLength);
        builder.Property(s => s.Mobile).HasMaxLength(Student.MobileMaxLength);
        builder.Property(s => s.DiscountPercent).HasPrecision(5, 2);

        builder.HasOne<Branch>().WithMany().HasForeignKey(s => s.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TrainingProgram>().WithMany().HasForeignKey(s => s.ProgramId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(s => s.Courses).WithOne().HasForeignKey(c => c.StudentId);

        builder.HasIndex(s => new { s.BranchId, s.ProgramId });
    }
}
