using System.Globalization;

namespace FeeLedger.Api.Shared.Time;

/// <summary>
/// A "day" in this system is a day in Bangladesh, whatever time zone the server runs in.
/// Bangladesh has used UTC+6 all year since 2009, so a fixed offset is exact and needs no time zone database.
/// </summary>
public static class DhakaTime
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(6);

    /// <summary>The start of the Dhaka day and the start of the next one, both in UTC.</summary>
    public static (DateTimeOffset Start, DateTimeOffset End) DayInUtc(DateOnly day)
    {
        var start = new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), Offset).ToUniversalTime();
        return (start, start.AddDays(1));
    }

    /// <summary>The start of the first Dhaka day and the end of the last one, both in UTC.</summary>
    public static (DateTimeOffset Start, DateTimeOffset End) RangeInUtc(DateOnly from, DateOnly to) =>
        (DayInUtc(from).Start, DayInUtc(to).End);

    /// <summary>The Dhaka date of a moment in time.</summary>
    public static DateOnly DayOf(DateTimeOffset moment) => DateOnly.FromDateTime(moment.ToOffset(Offset).DateTime);

    /// <summary>Reads a date in the form YYYY-MM-DD, or returns null.</summary>
    public static DateOnly? ParseDate(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            ? day
            : null;
}
