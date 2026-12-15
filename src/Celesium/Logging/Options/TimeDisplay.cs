namespace CopperDevs.Celesium;

/// <summary>
/// Different ways for time to be displayed 
/// </summary>
public enum TimeDisplay
{
    /// <summary>
    /// Fully disable time 
    /// </summary>
    None,

    // ReSharper disable once InconsistentNaming
    /// <summary>
    /// Display purely in UTC 
    /// </summary>
    /// <example>
    /// UTC 06:00:00
    /// </example>
    UTC,

    /// <summary>
    /// Display purely in the local time zone 
    /// </summary>
    /// <example>
    /// EST 01:00:00
    /// </example>
    Local,

    /// <summary>
    /// Display purely in both UTC and your local time zone 
    /// </summary>
    /// <example>
    /// EST 01:00:00 (UTC 06:00:00)
    /// </example>
    Both,
}