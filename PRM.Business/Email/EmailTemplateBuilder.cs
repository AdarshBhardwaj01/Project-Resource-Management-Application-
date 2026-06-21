using PRM.Business.Formatters;

namespace PRM.Business.Email;

public sealed record EmailContent(string Subject, string Body);

/// <summary>
/// Builds email subject/body pairs from domain data (Template Method / Builder).
/// </summary>
public static class EmailTemplateBuilder
{
    private const string Signature = "\n\nRegards,\nPRM Tool";

    public static EmailContent BuildTestEmail() =>
        new(
            "PRM Tool - Test Email",
            "This is a test email from PRM Tool.\n\n" +
            "If you received this message, SMTP email is configured correctly." +
            Signature);

    public static EmailContent BuildTimesheetReminderForEmployee(
        string employeeName,
        DateTime weekStartDate,
        int reminderNumber)
    {
        var weekLabel = DisplayFormatters.FormatDate(weekStartDate);
        return new EmailContent(
            $"Timesheet Reminder #{reminderNumber} - Week starting {weekLabel}",
            $"Dear {employeeName},\n\n" +
            $"This is reminder #{reminderNumber} to submit your timesheet for the week starting {weekLabel}.\n\n" +
            "Please log in to PRM Tool and submit your timesheet as soon as possible." +
            Signature);
    }

    public static EmailContent BuildTimesheetReminderForManager(
        string managerName,
        string employeeName,
        DateTime weekStartDate,
        int reminderNumber)
    {
        var weekLabel = DisplayFormatters.FormatDate(weekStartDate);
        return new EmailContent(
            $"Team Timesheet Reminder #{reminderNumber} - {employeeName} - Week starting {weekLabel}",
            $"Dear {managerName},\n\n" +
            $"Your team member {employeeName} has not submitted their timesheet for the week starting {weekLabel}.\n\n" +
            $"This is reminder #{reminderNumber} sent to the employee. Please follow up and ensure the timesheet is submitted promptly.\n\n" +
            "If the timesheet remains unsubmitted, it will be frozen and can only be restored by you from " +
            "Manager menu -> Restore Frozen Timesheets." +
            Signature);
    }

    public static EmailContent BuildTimesheetFrozenForEmployee(string employeeName, DateTime weekStartDate)
    {
        var weekLabel = DisplayFormatters.FormatDate(weekStartDate);
        return new EmailContent(
            $"Timesheet Frozen - Week starting {weekLabel}",
            $"Dear {employeeName},\n\n" +
            $"Your timesheet for the week starting {weekLabel} has been frozen because it was not submitted on time.\n\n" +
            "You cannot submit timesheets for any week until your manager restores access from " +
            "Manager menu -> Restore Frozen Timesheets." +
            Signature);
    }

    public static EmailContent BuildTimesheetFrozenForManager(
        string managerName,
        string employeeName,
        DateTime weekStartDate)
    {
        var weekLabel = DisplayFormatters.FormatDate(weekStartDate);
        return new EmailContent(
            $"Team Timesheet Missed - {employeeName} - Week starting {weekLabel}",
            $"Dear {managerName},\n\n" +
            $"{employeeName} did not submit their timesheet for the week starting {weekLabel}. " +
            "The timesheet has been frozen and the employee can no longer submit timesheets for any week.\n\n" +
            "To allow the employee to submit again, open PRM Tool as Manager and use " +
            "Restore Frozen Timesheets to restore access for that employee." +
            Signature);
    }

    public static EmailContent BuildProjectAtRisk(
        string managerName,
        string projectName,
        string healthStatus,
        string summary) =>
        new(
            $"Project AT RISK - {projectName}",
            $"Dear {managerName},\n\n" +
            $"Project \"{projectName}\" is now marked as {healthStatus}.\n\n" +
            $"{summary}\n\n" +
            "Please review allocations and project health in PRM Tool." +
            Signature);
}
