
using System.Globalization;
namespace CAMPUS.PL.Helpers;
/*
public static class DisplayExtensions
{
    public static string OrDash(this string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? "—" : value;
    }

    public static string ToDisplayDate(this DateTime value)
    {
        return value.ToString("yyyy-MM-dd HH:mm");
    }

    public static string ToTimeAgo(this DateTime value)
    {
        var span = DateTime.UtcNow - value.ToUniversalTime();
        if (span.TotalMinutes < 1)
            return "just now";
        if (span.TotalHours < 1)
            return $"{(int)span.TotalMinutes}m ago";
        if (span.TotalDays < 1)
            return $"{(int)span.TotalHours}h ago";
        return $"{(int)span.TotalDays}d ago";
    }
}

using System.Globalization;*/



/// <summary>Formats dates, names and empty values the same way on every page.</summary>
public static class DisplayExtensions
{
    private const string Dash = "—";
    private static readonly TimeZoneInfo DutchTime = TimeZoneInfo.FindSystemTimeZoneById("Europe/Amsterdam");

    /// <summary>Shows a UTC date as relative time: just now, 12 min ago, 3 h ago, yesterday, 5 days ago, or the date after 30 days.</summary>
    public static string ToTimeAgo(this DateTime utc) => utc.ToTimeAgo(DateTime.UtcNow);

    /// <summary>The same as ToTimeAgo, with "now" given, so it can be tested.</summary>
    public static string ToTimeAgo(this DateTime utc, DateTime nowUtc)
    {
        var span = nowUtc - utc;
        if (span.TotalMinutes < 1) return "just now";
        if (span.TotalHours < 1) return $"{(int)span.TotalMinutes} min ago";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} h ago";
        if (span.TotalDays < 2) return "yesterday";
        if (span.TotalDays <= 30) return $"{(int)span.TotalDays} days ago";
        return ToDutch(utc).ToString("d MMM yyyy", CultureInfo.InvariantCulture);
    }

    /// <summary>Shows a UTC date in Dutch time, for example 6 Oct 2026, 14:05.</summary>
    public static string ToDisplayDate(this DateTime utc) =>
        ToDutch(utc).ToString("d MMM yyyy, HH:mm", CultureInfo.InvariantCulture);

    /// <summary>Shows a UTC date in Dutch time, or a dash when it's empty.</summary>
    public static string ToDisplayDate(this DateTime? utc) => utc.HasValue ? utc.Value.ToDisplayDate() : Dash;

    /// <summary>The first letters of the first and last word of a name, for example AM for Alex Morgan.</summary>
    public static string Initials(this string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return string.Empty;
        if (parts.Length == 1) return parts[0][..1].ToUpperInvariant();
        return (parts[0][..1] + parts[^1][..1]).ToUpperInvariant();
    }

    /// <summary>The text, or a dash when it's empty.</summary>
    public static string OrDash(this string? value) => string.IsNullOrWhiteSpace(value) ? Dash : value;

    private static DateTime ToDutch(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), DutchTime);
}
