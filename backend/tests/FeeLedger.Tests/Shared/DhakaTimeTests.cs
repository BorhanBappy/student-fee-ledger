using FeeLedger.Api.Shared.Time;

namespace FeeLedger.Tests.Shared;

public sealed class DhakaTimeTests
{
    [Fact]
    public void A_Dhaka_day_starts_at_18_00_UTC_the_day_before()
    {
        var (start, end) = DhakaTime.DayInUtc(new DateOnly(2026, 12, 8));

        Assert.Equal(new DateTimeOffset(2026, 12, 7, 18, 0, 0, TimeSpan.Zero), start);
        Assert.Equal(new DateTimeOffset(2026, 12, 8, 18, 0, 0, TimeSpan.Zero), end);
        Assert.Equal(TimeSpan.Zero, start.Offset);
    }

    [Theory]
    [InlineData("2026-12-08", true)]
    [InlineData("2026-02-29", false)]
    [InlineData("2026-13-01", false)]
    [InlineData("08-12-2026", false)]
    [InlineData("2026-12-8", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Only_a_real_date_in_the_form_YYYY_MM_DD_is_read(string? value, bool valid)
    {
        Assert.Equal(valid, DhakaTime.ParseDate(value) is not null);
    }
}
