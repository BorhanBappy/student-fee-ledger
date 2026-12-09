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

public sealed record BranchCollection(
    Guid BranchId, string BranchName, string BranchCode, long Collected, long Reversed, long Net);

/// <summary>One day, month or year of a collection summary. Key is YYYY-MM-DD, YYYY-MM or YYYY.</summary>
public sealed record PeriodCollection(string Key, long Collected, long Reversed, long Net);

/// <summary>
/// The money of one branch, or of all branches, over a range of Dhaka days. The rules are those of the daily
/// report: a payment counts on the day it was received, a reversal on the day it was made.
/// </summary>
public sealed record CollectionSummaryResponse(
    DateOnly From,
    DateOnly To,
    Guid? BranchId,
    long TotalCollected,
    long TotalReversed,
    long Net,
    string PeriodUnit,
    IReadOnlyList<BranchCollection> Branches,
    IReadOnlyList<PeriodCollection> Periods);
