namespace FeeLedger.Api.Modules.Catalog.Domain;

public sealed class Course
{
    public const int NameMaxLength = 100;

    /// <summary>An upper limit that keeps every sum of fees far from overflowing.</summary>
    public const long MaxFee = 1_000_000_000;

    private Course()
    {
    }

    public Course(string name, long fee)
    {
        Name = name;
        Fee = fee;
    }

    public long Id { get; private set; }

    public long ProgramId { get; private set; }

    public string Name { get; private set; } = "";

    /// <summary>Current fee in whole taka. A student keeps a copy of the fee taken at admission.</summary>
    public long Fee { get; private set; }

    public void ChangeFee(long fee) => Fee = fee;
}
