using PRM.Common.Helpers;

namespace PRM.Api.Helpers;

public static class WeekQueryParser
{
    public static DateTime? ParseOptional(string? weekStart)
    {
        if (string.IsNullOrWhiteSpace(weekStart))
        {
            return null;
        }

        return DateValidator.ParseRequired(weekStart, "Week start date");
    }
}
