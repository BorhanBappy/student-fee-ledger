using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Modules.Enrollment.Domain;

public sealed class StudentCourse : Entity
{
    private StudentCourse()
    {
    }

    public StudentCourse(Guid courseId, long fee, long discount)
    {
        CourseId = courseId;
        Fee = fee;
        Discount = discount;
        Payable = fee - discount;
    }

    public Guid StudentId { get; private set; }

    public Guid CourseId { get; private set; }

    public long Fee { get; private set; }

    public long Discount { get; private set; }

    public long Payable { get; private set; }
}
