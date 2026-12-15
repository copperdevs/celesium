namespace CopperDevs.Celesium;

public static class TimeUtility
{
    /// <returns>Milliseconds since Unix Epoch</returns>
    [Obsolete("Use DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()")]
    public static long UtcNow() => MillisecondsFrom01Jan1970(DateTimeOffset.UtcNow);

    public static readonly DateTimeOffset Date01Jan1970 = new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static long MillisecondsFrom01Jan1970(DateTimeOffset dt) => (dt - Date01Jan1970).Ticks / TimeSpan.TicksPerMillisecond;

    public static string GetLocalTimeZoneName(DateTime dateTime) => GetTimeZoneName(TimeZoneInfo.Local, dateTime);

    public static string GetTimeZoneName(TimeZoneInfo timeZone, DateTime dateTime)
    {
        return timeZone.IsDaylightSavingTime(dateTime)
            ? timeZone.DaylightName
            : timeZone.StandardName;
    }
    
    public static string GetLocalTimeZoneAbbreviation(DateTime dateTime) => GetTimeZoneAbbreviation(TimeZoneInfo.Local, dateTime);

    public static string GetTimeZoneAbbreviation(TimeZoneInfo timeZone, DateTime dateTime)
    {
        var name = GetTimeZoneName(timeZone, dateTime);

        // Takes the capital letters of each word (e.g., "Central Daylight Time" -> "CDT")
        return string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(word => char.ToUpperInvariant(word[0])));
    }
}