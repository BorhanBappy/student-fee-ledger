namespace FeeLedger.Api.Modules.Enrollment.Domain;

/// <summary>
/// The discount is rounded once, on the total fee. It is then split over the courses
/// so that the course discounts always add up to the total discount.
/// </summary>
public static class DiscountCalculator
{
    public static IReadOnlyList<long> SplitByCourse(IReadOnlyList<long> fees, decimal discountPercent)
    {
        var totalDiscount = (long)Math.Round(
            fees.Sum() * discountPercent / 100m, 0, MidpointRounding.AwayFromZero);

        var exact = fees.Select(fee => fee * discountPercent / 100m).ToList();
        var shares = exact.Select(value => (long)Math.Floor(value)).ToArray();

        // Hand out the remaining taka, one each, to the courses that lost the largest fraction.
        // OrderByDescending is stable, so on a tie the earlier course wins.
        var remaining = (int)(totalDiscount - shares.Sum());
        foreach (var index in Enumerable.Range(0, fees.Count)
                     .OrderByDescending(i => exact[i] - shares[i])
                     .Take(remaining))
        {
            shares[index]++;
        }

        return shares;
    }
}
