namespace FeeLedger.Api.Modules.Reports.Features;

public sealed record CollectedPayment(
    Guid PaymentId,
    string ReceiptNo,
    Guid StudentId,
    string StudentName,
    long Amount,
    DateTimeOffset ReceivedAt);

public sealed record CollectedReversal(
    Guid ReversalId,
    Guid PaymentId,
    string ReceiptNo,
    Guid StudentId,
    string StudentName,
    long Amount,
    string Reason,
    DateTimeOffset ReceivedAt,
    DateTimeOffset ReversedAt);

/// <summary>
/// The money of one branch on one Dhaka day. Payments count on the day they were received and
/// reversals on the day they were made, so a later reversal never changes an earlier day.
/// </summary>
public sealed record CollectionResponse(
    Guid BranchId,
    string BranchName,
    DateOnly Date,
    long TotalCollected,
    long TotalReversed,
    long Net,
    IReadOnlyList<CollectedPayment> Payments,
    IReadOnlyList<CollectedReversal> Reversals);

public sealed record ProgramDue(
    Guid ProgramId,
    string ProgramName,
    int StudentCount,
    long TotalPayable,
    long TotalPaid,
    long TotalDue);

/// <summary>What the students admitted at one branch still owe, by program.</summary>
public sealed record DueReportResponse(
    Guid BranchId,
    string BranchName,
    int StudentCount,
    long TotalPayable,
    long TotalPaid,
    long TotalDue,
    IReadOnlyList<ProgramDue> Programs);
