using FeeLedger.Api.Shared.Domain;

namespace FeeLedger.Api.Modules.Organization.Domain;

public sealed class Branch : Entity
{
    public const int NameMaxLength = 100;

    private Branch()
    {
    }

    public Branch(string name, string code)
    {
        Name = name;
        Code = code;
    }

    public string Name { get; private set; } = "";

    /// <summary>Three digits. It is the first part of every receipt number of this branch.</summary>
    public string Code { get; private set; } = "";

    /// <summary>Serial of the last receipt issued by this branch. Increased inside the payment transaction.</summary>
    public long LastReceiptSerial { get; private set; }
}
