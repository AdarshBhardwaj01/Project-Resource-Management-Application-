using PRM.Models.Entities;

namespace PRM.Business.Helpers;

internal static class ManagerDisplayHelper
{
    public static string FormatUtilisationNote(int currentUtilisation)
    {
        return currentUtilisation == 0
            ? "fully on bench"
            : $"{100 - currentUtilisation}% available";
    }

    public static string FormatSkills(IEnumerable<ResourceSkill> skills)
    {
        var skillNames = skills
            .Select(skill => skill.Skill.Name)
            .Distinct()
            .OrderBy(name => name)
            .ToList();
        return skillNames.Count == 0 ? "(none)" : string.Join(", ", skillNames);
    }

    public static string FormatAvailability(int usedPercent, int availablePercent)
    {
        return usedPercent >= 100
            ? "0% free"
            : $"{availablePercent}% free";
    }

    public static string FormatCurrentStatus(int usedPercent)
    {
        if (usedPercent == 0)
        {
            return "BENCH (100%)";
        }

        return $"ALLOCATED ({usedPercent}%)";
    }

    public static string GetRecentActivityTags(Resource employee)
    {
        var fourWeeksAgo = DateTime.UtcNow.Date.AddDays(-28);
        var tags = employee.Timesheets
            .Where(timesheet => timesheet.WeekStartDate.Date >= fourWeeksAgo)
            .SelectMany(timesheet => timesheet.Entries)
            .SelectMany(entry => entry.ActivityTags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(tag => tag, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return tags.Count == 0 ? "(none)" : string.Join(", ", tags);
    }
}
