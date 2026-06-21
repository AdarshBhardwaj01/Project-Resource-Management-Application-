using PRM.Business.Formatters;
using PRM.Models.Entities;

namespace PRM.Business.Helpers.SkillMatch;

/// <summary>
/// Builds user-facing messages for skill-match outcomes.
/// </summary>
internal static class SkillMatchMessageBuilder
{
    public static string BuildNoMatchReason(SkillMatchRequirementParse parsed)
    {
        if (parsed.SkillKeywords.Count > 0 && parsed.HasAvailabilityConstraint)
        {
            if (parsed.AvailableFromDate.HasValue)
            {
                return
                    $"No employees on your team match the required skills with at least " +
                    $"{parsed.RequiredAvailablePercent}% availability from " +
                    $"{DisplayFormatters.FormatDate(parsed.AvailableFromDate.Value)}.";
            }

            return
                $"No employees on your team match the required skills with at least " +
                $"{parsed.RequiredAvailablePercent}% availability.";
        }

        if (parsed.HasAvailabilityConstraint)
        {
            if (parsed.AvailableFromDate.HasValue)
            {
                return
                    $"No employees on your team have at least {parsed.RequiredAvailablePercent}% availability " +
                    $"from {DisplayFormatters.FormatDate(parsed.AvailableFromDate.Value)}.";
            }

            return
                $"No employees on your team have at least {parsed.RequiredAvailablePercent}% availability.";
        }

        return "No matching employees with the required skills were found on your team.";
    }

    public static string BuildSingleEmployeeNoMatchReason(
        SkillMatchRequirementParse parsed,
        bool searchEntireOrganization)
    {
        var scope = searchEntireOrganization ? "the organization" : "your team";
        if (parsed.SkillKeywords.Count > 1)
        {
            return $"No single employee in {scope} matches all the required skills together.";
        }

        return $"No single employee in {scope} matches the required skill.";
    }

    public static string FormatRecentActivity(Resource resource, IReadOnlyList<string> skillKeywords)
    {
        var fourWeeksAgo = DateTime.UtcNow.Date.AddDays(-28);
        var tags = resource.Timesheets
            .Where(timesheet => timesheet.WeekStartDate.Date >= fourWeeksAgo)
            .SelectMany(timesheet => timesheet.Entries)
            .SelectMany(entry => entry.ActivityTags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(tag => tag, StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (tags.Count == 0)
        {
            return "(none)";
        }

        if (skillKeywords.Count > 0)
        {
            var matchedTag = tags.FirstOrDefault(tag =>
                skillKeywords.Any(keyword => SkillMatchScorer.SkillMatchesKeyword(tag, keyword)));
            if (matchedTag is not null)
            {
                return $"{matchedTag} ✓";
            }
        }

        return "(none)";
    }
}
