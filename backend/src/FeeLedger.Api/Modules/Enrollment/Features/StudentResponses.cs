using FeeLedger.Api.Modules.Billing.Features;

namespace FeeLedger.Api.Modules.Enrollment.Features;

public sealed record StudentCourseResponse(Guid CourseId, string Name, long Fee, long Discount, long Payable);

public sealed record StudentSummaryResponse(
    Guid Id,
    string Name,
    string Mobile,
    string BranchName,
    string ProgramName,
    long TotalPayable,
    long TotalPaid,
    long Due);

public sealed record StudentDetailsResponse(
    Guid Id,
    string Name,
    string Mobile,
    Guid BranchId,
    string BranchName,
    Guid ProgramId,
    string ProgramName,
    decimal DiscountPercent,
    long TotalFee,
    long TotalDiscount,
    long TotalPayable,
    long TotalPaid,
    long Due,
    DateTimeOffset EnrolledAt,
    IReadOnlyList<StudentCourseResponse> Courses,
    IReadOnlyList<PaymentResponse> Payments);
