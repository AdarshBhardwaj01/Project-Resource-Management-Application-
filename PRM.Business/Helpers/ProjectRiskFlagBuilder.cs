using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Common.Constants;
using PRM.Common.Helpers;
using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;
using PRM.Models.Enums;

namespace PRM.Business.Helpers;

public static class ProjectRiskFlagBuilder
{
    public static IReadOnlyList<Allocation> GetScheduledAllocations(Project project, DateTime today)
    {
        return project.Allocations
            .Where(allocation =>
                allocation.ToDate.Date > today &&
                allocation.Resource.User.IsActive &&
                UserRoleHelper.HasRole(allocation.Resource.User, ApplicationRole.Employee))
            .OrderBy(allocation => allocation.Resource.User.FullName)
            .ToList();
    }

    public static List<ManagerProjectRiskFlagDto> Build(
        Project project,
        IReadOnlyList<Allocation> allocations,
        DateTime today)
    {
        var flags = new List<ManagerProjectRiskFlagDto>();
        var lastWeekStart = today.AddDays(-7);
        foreach (var milestone in project.Milestones.Where(m => m.DueDate.Date < today && m.Status != MilestoneStatus.Done))
        {
            var daysOverdue = (today - milestone.DueDate.Date).Days;
            flags.Add(new ManagerProjectRiskFlagDto
            {
                IsPositive = false,
                Message = $"{milestone.Title} milestone is {daysOverdue} days overdue"
            });
        }

        foreach (var allocation in allocations.Where(a =>
                     AllocationDateRules.IsCurrentlyActive(a.FromDate, a.ToDate, today)))
        {
            var expectedHours = allocation.UtilisationPercent * SystemDefaults.MaxWeeklyHours / 100;
            var loggedHours = project.TimesheetEntries
                .Where(entry =>
                    entry.Timesheet.UserId == allocation.UserId &&
                    entry.Timesheet.WeekStartDate.Date >= lastWeekStart.AddDays(-6))
                .Sum(entry => entry.Hours);
            if (loggedHours < expectedHours)
            {
                flags.Add(new ManagerProjectRiskFlagDto
                {
                    IsPositive = false,
                    Message =
                        $"{allocation.Resource.User.FullName} logged only {loggedHours:0} hrs last week " +
                        $"(expected {expectedHours:0} hrs)"
                });
            }
        }

        if (allocations.Count > 0)
        {
            flags.Add(new ManagerProjectRiskFlagDto
            {
                IsPositive = true,
                Message = "Resources are correctly allocated"
            });
        }

        return flags;
    }
}
