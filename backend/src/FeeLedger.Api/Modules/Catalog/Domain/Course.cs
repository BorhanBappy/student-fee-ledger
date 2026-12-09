using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Modules.Catalog.Domain;

public sealed class Course : Entity
{
    public const int NameMaxLength = 100;

    /// <summary>An upper limit that keeps every sum of fees far from overflowing.</summary>
    public const long MaxFee = 1_000_000_000;

    private Course()
    {
    }

    public Course(string name, long fee, int sortOrder)
    {
        SortOrder = sortOrder;
        Name = name;
        Fee = fee;
    }

    public Course(Guid programId, string name, long fee, int sortOrder) : this(name, fee, sortOrder)
    {
        ProgramId = programId;
    }

    public Guid ProgramId { get; private set; }

    public string Name { get; private set; } = "";

    /// <summary>Current fee in whole taka. A student keeps a copy of the fee taken at admission.</summary>
    public long Fee { get; private set; }

    /// <summary>Position inside the program. Ids created in the same millisecond have no reliable order.</summary>
    public int SortOrder { get; private set; }

    public void ChangeFee(long fee) => Fee = fee;
}
