using Microsoft.Extensions.Logging;
using PRM.Business.Email;
using PRM.Business.Interfaces.Services;

namespace PRM.Business.Services;

/// <summary>
/// Orchestrates email templates and SMTP delivery (Facade pattern).
/// </summary>
public class SmtpEmailNotificationService : IEmailNotificationService
{
    private readonly ISmtpEmailSender _emailSender;
    private readonly ILogger<SmtpEmailNotificationService> _logger;

    public SmtpEmailNotificationService(
        ISmtpEmailSender emailSender,
        ILogger<SmtpEmailNotificationService> logger)
    {
        _emailSender = emailSender;
        _logger = logger;
    }

    public Task SendTestEmailAsync(string toEmail, CancellationToken cancellationToken = default)
    {
        var content = EmailTemplateBuilder.BuildTestEmail();
        _logger.LogInformation("Sending PRM test email to {RecipientEmail}.", toEmail);
        return SendToAsync([toEmail], content, cancellationToken);
    }

    public async Task SendTimesheetReminderAsync(
        string employeeEmail,
        string employeeName,
        string managerEmail,
        string managerName,
        DateTime weekStartDate,
        int reminderNumber,
        CancellationToken cancellationToken = default)
    {
        var employeeContent = EmailTemplateBuilder.BuildTimesheetReminderForEmployee(
            employeeName,
            weekStartDate,
            reminderNumber);
        _logger.LogInformation(
            "Timesheet reminder #{ReminderNumber} for week {WeekStart:dd-MMM-yyyy} | Employee: {EmployeeName} <{EmployeeEmail}>",
            reminderNumber,
            weekStartDate,
            employeeName,
            employeeEmail);
        await SendToAsync([employeeEmail], employeeContent, cancellationToken);

        if (string.IsNullOrWhiteSpace(managerEmail))
        {
            return;
        }

        var managerContent = EmailTemplateBuilder.BuildTimesheetReminderForManager(
            managerName,
            employeeName,
            weekStartDate,
            reminderNumber);
        _logger.LogInformation(
            "Timesheet reminder #{ReminderNumber} manager notification for week {WeekStart:dd-MMM-yyyy} | " +
            "Manager: {ManagerName} <{ManagerEmail}> | Employee: {EmployeeName}",
            reminderNumber,
            weekStartDate,
            managerName,
            managerEmail,
            employeeName);
        await SendToAsync([managerEmail], managerContent, cancellationToken);
    }

    public async Task SendTimesheetFrozenAsync(
        string employeeEmail,
        string employeeName,
        string managerEmail,
        string managerName,
        DateTime weekStartDate,
        CancellationToken cancellationToken = default)
    {
        var employeeContent = EmailTemplateBuilder.BuildTimesheetFrozenForEmployee(employeeName, weekStartDate);
        _logger.LogInformation(
            "Timesheet frozen notification for week {WeekStart:dd-MMM-yyyy} | Employee: {EmployeeName} <{EmployeeEmail}>",
            weekStartDate,
            employeeName,
            employeeEmail);
        await SendToAsync([employeeEmail], employeeContent, cancellationToken);

        if (string.IsNullOrWhiteSpace(managerEmail))
        {
            return;
        }

        var managerContent = EmailTemplateBuilder.BuildTimesheetFrozenForManager(
            managerName,
            employeeName,
            weekStartDate);
        _logger.LogInformation(
            "Timesheet frozen manager notification for week {WeekStart:dd-MMM-yyyy} | " +
            "Manager: {ManagerName} <{ManagerEmail}> | Employee: {EmployeeName}",
            weekStartDate,
            managerName,
            managerEmail,
            employeeName);
        await SendToAsync([managerEmail], managerContent, cancellationToken);
    }

    public Task SendProjectAtRiskAsync(
        string managerEmail,
        string managerName,
        string projectName,
        string healthStatus,
        string summary,
        CancellationToken cancellationToken = default)
    {
        var content = EmailTemplateBuilder.BuildProjectAtRisk(managerName, projectName, healthStatus, summary);
        _logger.LogInformation(
            "Project AT RISK notification | Project: {ProjectName} | Manager: {ManagerName} <{ManagerEmail}>",
            projectName,
            managerName,
            managerEmail);
        return SendToAsync([managerEmail], content, cancellationToken);
    }

    private Task SendToAsync(
        IReadOnlyList<string> toAddresses,
        EmailContent content,
        CancellationToken cancellationToken)
    {
        return _emailSender.SendAsync(
            toAddresses,
            ccAddresses: [],
            content.Subject,
            content.Body,
            cancellationToken);
    }
}
