using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Modules.Enrollment.Domain;

/// <summary>One admission. The fees are copied here, so later fee changes do not affect the student.</summary>
public sealed class Student : Entity
{
    public const int NameMaxLength = 100;
    public const int MobileMaxLength = 16;

    private Student()
    {
    }

    public Student(
        string name,
        string mobile,
        Guid branchId,
        Guid programId,
        decimal discountPercent,
        IReadOnlyList<(Guid CourseId, long Fee)> courses)
    {
        var discounts = DiscountCalculator.SplitByCourse(courses.Select(c => c.Fee).ToList(), discountPercent);

        Name = name;
        Mobile = mobile;
        BranchId = branchId;
        ProgramId = programId;
        DiscountPercent = discountPercent;
        Courses = courses.Select((c, i) => new StudentCourse(c.CourseId, c.Fee, discounts[i])).ToList();
        TotalFee = Courses.Sum(c => c.Fee);
        TotalDiscount = Courses.Sum(c => c.Discount);
        TotalPayable = TotalFee - TotalDiscount;
    }

    public string Name { get; private set; } = "";

    public string Mobile { get; private set; } = "";

    /// <summary>The branch where the student was admitted. Payments may be made at any branch.</summary>
    public Guid BranchId { get; private set; }

    public Guid ProgramId { get; private set; }

    public decimal DiscountPercent { get; private set; }

    public long TotalFee { get; private set; }

    public long TotalDiscount { get; private set; }

    public long TotalPayable { get; private set; }

    public List<StudentCourse> Courses { get; private set; } = [];
}
