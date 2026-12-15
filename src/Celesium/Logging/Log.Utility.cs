using System.Globalization;

namespace CopperDevs.Celesium;

public static partial class Log
{
    private static string CreateTimeText(DateTime utcNow)
    {
        if (TimeDisplay == TimeDisplay.None)
            return string.Empty;

        string time;

        switch (TimeDisplay)
        {
            case TimeDisplay.UTC:
            {
                time = $"{(ShouldDisplayTimeZones ? "UTC " : string.Empty)}{utcNow.ToString(TimeFormat, CultureInfo.InvariantCulture)}";
                break;
            }
            case TimeDisplay.Local:
            {
                var local = utcNow.ToLocalTime();
                time = $"{(ShouldDisplayTimeZones ? $"{TimeUtility.GetLocalTimeZoneAbbreviation(local)} " : string.Empty)}{local.ToString(TimeFormat, CultureInfo.InvariantCulture)}";
                break;
            }
            case TimeDisplay.Both:
            {
                var local = utcNow.ToLocalTime();
                time =
                    $"{(ShouldDisplayTimeZones ? $"{TimeUtility.GetLocalTimeZoneAbbreviation(local)} " : string.Empty)}{local.ToString(TimeFormat, CultureInfo.InvariantCulture)} ({(ShouldDisplayTimeZones ? "UTC " : string.Empty)}{utcNow.ToString(TimeFormat, CultureInfo.InvariantCulture)})";
                break;
            }
            case TimeDisplay.None:
            default:
                throw new ArgumentOutOfRangeException();
        }

        return $"{AnsiColors.Black}{AnsiColors.LightGrayBackground}{time}{AnsiColors.Black}{AnsiColors.Reset} ";
    }
}