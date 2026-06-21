using PRM.Models.Enums;

namespace PRM.Business.Formatters;

/// <summary>
/// Centralizes enum-to-display-string formatting (DRY / Single Responsibility).
/// </summary>
public static class DisplayFormatters
{
    public static string FormatProjectStatus(ProjectStatus status)
    {
        return status == ProjectStatus.OnHold
            ? "ON_HOLD"
            : status.ToString().ToUpperInvariant();
    }

    public static string FormatMilestoneStatus(MilestoneStatus status)
    {
        return status switch
        {
            MilestoneStatus.NotStarted => "NOT_STARTED",
            MilestoneStatus.InProgress => "IN_PROGRESS",
            MilestoneStatus.Done => "DONE",
            _ => status.ToString().ToUpperInvariant()
        };
    }

    public static string FormatProjectHealthStatus(ProjectHealthStatus status)
    {
        return status switch
        {
            ProjectHealthStatus.AtRisk => "AT RISK",
            ProjectHealthStatus.Attention => "ATTENTION",
            _ => "ON TRACK"
        };
    }

    public static string FormatShortDate(DateTime date) => date.ToString("dd-MMM-yy");

    public static string FormatDate(DateTime date) => date.ToString("dd-MMM-yyyy");
}
