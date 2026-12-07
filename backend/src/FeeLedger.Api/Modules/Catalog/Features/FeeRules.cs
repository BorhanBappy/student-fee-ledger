using FeeLedger.Api.Modules.Catalog.Domain;
using FeeLedger.Api.Shared.Errors;

namespace FeeLedger.Api.Modules.Catalog.Features;

internal static class FeeRules
{
    public static long Require(long? fee) => fee switch
    {
        null => throw AppException.BadRequest("Enter the fee."),
        < 0 => throw AppException.BadRequest("The fee cannot be negative."),
        > Course.MaxFee => throw AppException.BadRequest("The fee is too large."),
        _ => fee.Value
    };
}
