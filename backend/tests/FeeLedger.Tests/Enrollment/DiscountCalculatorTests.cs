using FeeLedger.Api.Modules.Enrollment.Domain;

namespace FeeLedger.Tests.Enrollment;

public sealed class DiscountCalculatorTests
{
    [Theory]
    [InlineData(875, 10, 88)]       // 87.5 goes up
    [InlineData(865, 10, 87)]       // 86.5 goes up, not to the even number
    [InlineData(874, 10, 87)]       // 87.4 goes down
    [InlineData(22000, 15, 3300)]
    [InlineData(10000, 12.25, 1225)]
    [InlineData(5000, 0, 0)]
    [InlineData(5000, 100, 5000)]
    public void Total_discount_is_rounded_half_up(long fee, double percent, long expected)
    {
        Assert.Equal([expected], DiscountCalculator.SplitByCourse([fee], (decimal)percent));
    }

    [Fact]
    public void Rounding_remainder_goes_to_the_earlier_courses()
    {
        // The total discount is 31.5, so 32. Each course alone would be 10.5.
        Assert.Equal([11L, 11L, 10L], DiscountCalculator.SplitByCourse([105, 105, 105], 10));
    }

    [Fact]
    public void Course_discounts_always_add_up_to_the_total_and_never_exceed_the_fee()
    {
        var random = new Random(1);

        for (var run = 0; run < 2000; run++)
        {
            var fees = Enumerable.Range(0, random.Next(1, 8)).Select(_ => (long)random.Next(0, 100_000)).ToList();
            var percent = random.Next(0, 10_001) / 100m;

            var shares = DiscountCalculator.SplitByCourse(fees, percent);

            Assert.Equal((long)Math.Round(fees.Sum() * percent / 100m, 0, MidpointRounding.AwayFromZero), shares.Sum());
            Assert.All(shares.Zip(fees), pair => Assert.InRange(pair.First, 0, pair.Second));
        }
    }
}
