using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Modules.Enrollment.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeeLedger.Api.Modules.Enrollment.Persistence;

public sealed class StudentCourseConfiguration : IEntityTypeConfiguration<StudentCourse>
{
    public void Configure(EntityTypeBuilder<StudentCourse> builder)
    {
        builder.ToTable("student_courses");
        builder.HasIndex(c => new { c.StudentId, c.CourseId }).IsUnique();
        builder.HasOne<Course>().WithMany().HasForeignKey(c => c.CourseId).OnDelete(DeleteBehavior.Restrict);
    }
}
