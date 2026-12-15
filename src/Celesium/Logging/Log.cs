// ReSharper disable MemberCanBePrivate.Global

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace CopperDevs.Celesium;

/// <summary>
/// Main log class that holds all the preset log methods
/// </summary>
[SuppressMessage("Usage", "CA2211:Non-constant fields should not be visible")]
public static partial class Log
{
    /// <summary>
    /// Should any logs be written
    /// </summary>
    // ReSharper disable once FieldCanBeMadeReadOnly.Global
    // ReSharper disable once ConvertToConstant.Global
    // ReSharper disable once MemberCanBePrivate.Global
    public static bool WritingEnabled = true;

    /// <summary>
    /// Should timestamps be logged alongside the message
    /// </summary>
    // ReSharper disable once FieldCanBeMadeReadOnly.Global
    // ReSharper disable once ConvertToConstant.Global
    // ReSharper disable once MemberCanBePrivate.Global
    [Obsolete("Use Log.TimeDisplay instead")]
    public static bool IncludeTimestamps
    {
        get => TimeDisplay != TimeDisplay.None;
        set => TimeDisplay = value ? TimeDisplay.Both : TimeDisplay.None;
    }

    /// <summary>
    /// Should exceptions logs hide the full stack trace
    /// </summary>
    // ReSharper disable once FieldCanBeMadeReadOnly.Global
    // ReSharper disable once ConvertToConstant.Global
    // ReSharper disable once MemberCanBePrivate.Global
    public static bool SimpleExceptions = false;

    /// <summary>
    /// How lists should be printed to console
    /// </summary>
    public static ListLogType ListLogType = ListLogType.Multiple;

    /// <summary>
    /// How timestamps should be logged
    /// </summary>
    public static TimeDisplay TimeDisplay = TimeDisplay.Both;

    /// <summary>
    /// Should time zones be displayed alongside the time
    /// </summary>
    /// <remarks>
    /// Time zone abbreviations are automatically interpolated from the timezone name
    /// <code>
    /// Eastern Standard Time -> EST
    /// </code>
    /// </remarks>
    // ReSharper disable once FieldCanBeMadeReadOnly.Global
    // ReSharper disable once ConvertToConstant.Global
    // ReSharper disable once MemberCanBePrivate.Global
    public static bool ShouldDisplayTimeZones = true;

    /// <summary>
    /// How the time should be formatted when logged
    /// </summary>
    // ReSharper disable once FieldCanBeMadeReadOnly.Global
    // ReSharper disable once ConvertToConstant.Global
    // ReSharper disable once MemberCanBePrivate.Global
    public static string TimeFormat = "HH:mm:ss.fff";

    /// <summary>
    /// Invoked whenever a log is actually written
    /// </summary>
    /// <remarks>
    /// Ignores <see cref="WritingEnabled"/>
    /// </remarks>
    // ReSharper disable once FieldCanBeMadeReadOnly.Global
    // ReSharper disable once ConvertToConstant.Global
    // ReSharper disable once MemberCanBePrivate.Global
    public static Action<LoggedMessage> OnLog = null!;
}