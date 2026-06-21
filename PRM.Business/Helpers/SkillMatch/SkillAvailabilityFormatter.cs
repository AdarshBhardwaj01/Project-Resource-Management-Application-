using PRM.Business.Formatters;

namespace PRM.Business.Helpers.SkillMatch;

/// <summary>
/// Formats availability display strings for skill-match results.
/// </summary>
internal static class SkillAvailabilityFormatter
{
    public static string FormatAvailabilityForDate(
        int usedPercent,
        bool isOnBench,
        DateTime? availableFromDate)
    {
        var availablePercent = usedPercent >= 100 ? 0 : Math.Max(0, 100 - usedPercent);
        var availabilityText = availablePercent switch
        {
            100 when isOnBench || usedPercent == 0 => "100% free",
            100 => "100% free",
            0 => "0% free",
            _ => $"{availablePercent}% free"
        };
        if (!availableFromDate.HasValue)
        {
            return availabilityText;
        }

        return $"{availabilityText} from {DisplayFormatters.FormatDate(availableFromDate.Value)}";
    }

    public static string FormatTableAvailability(bool isOnBench, int usedPercent, string availability)
    {
        if (isOnBench && usedPercent == 0)
        {
            return availability.Contains("from", StringComparison.OrdinalIgnoreCase)
                ? availability
                : "100% free";
        }

        if (usedPercent >= 100)
        {
            return availability.Contains("from", StringComparison.OrdinalIgnoreCase)
                ? availability
                : "0% free";
        }

        if (usedPercent == 0)
        {
            return availability.Contains("from", StringComparison.OrdinalIgnoreCase)
                ? availability
                : "100% free";
        }

        if (availability.Contains('%'))
        {
            return availability;
        }

        return $"{100 - usedPercent}% free";
    }
}
