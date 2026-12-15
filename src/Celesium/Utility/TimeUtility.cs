namespace CopperDevs.Celesium;

public static class TimeUtility
{
    /// <returns>Milliseconds since Unix Epoch</returns>
    [Obsolete("Use DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()")]
    public static long UtcNow() => MillisecondsFrom01Jan1970(DateTimeOffset.UtcNow);

    public static readonly DateTimeOffset Date01Jan1970 = new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static long MillisecondsFrom01Jan1970(DateTimeOffset dt) => (dt - Date01Jan1970).Ticks / TimeSpan.TicksPerMillisecond;
}