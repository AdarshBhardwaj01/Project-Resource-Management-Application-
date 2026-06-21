using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Common.Exceptions;
using PRM.Common.Helpers;
using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;
using PRM.Models.Enums;

namespace PRM.Business.Services.Manager;

public class ManagerTimesheetService : IManagerTimesheetService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly ITimesheetRepository _timesheetRepository;
    private readonly IManagerAccessValidator _accessValidator;

    public ManagerTimesheetService(
        IResourceRepository resourceRepository,
        ITimesheetRepository timesheetRepository,
        IManagerAccessValidator accessValidator)
    {
        _resourceRepository = resourceRepository;
        _timesheetRepository = timesheetRepository;
        _accessValidator = accessValidator;
    }

    public async Task<ManagerTeamTimesheetsResponse> GetTeamTimesheetsAsync(
        int managerUserId,
        DateTime? weekStartDate,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var weekStart = WeekHelper.GetWeekStartDate(weekStartDate ?? DateTime.UtcNow.Date);
        var weekEnd = WeekHelper.GetWeekWorkingEndDate(weekStart);
        var today = DateTime.UtcNow.Date;
        var teamResources = await _resourceRepository.GetTeamResourcesWithAllocationsAsync(
            managerUserId,
            weekStart,
            weekEnd,
            cancellationToken);
        var userIds = teamResources.Select(resource => resource.UserId).ToList();
        var timesheets = await _timesheetRepository.GetByUserIdsForWeekAsync(
            userIds,
            weekStart,
            cancellationToken);
        var timesheetByUser = timesheets.ToDictionary(timesheet => timesheet.UserId);
        var rows = new List<ManagerTeamTimesheetRowDto>();
        foreach (var resource in teamResources)
        {
            timesheetByUser.TryGetValue(resource.UserId, out var timesheet);
            var weekAllocations = resource.Allocations
                .Where(allocation =>
                    allocation.FromDate.Date <= weekEnd &&
                    allocation.ToDate.Date >= weekStart)
                .OrderBy(allocation => allocation.Project.Name)
                .ToList();
            if (weekAllocations.Count == 0)
            {
                continue;
            }

            foreach (var allocation in weekAllocations)
            {
                var entry = timesheet?.Entries.FirstOrDefault(item => item.ProjectId == allocation.ProjectId);
                rows.Add(new ManagerTeamTimesheetRowDto
                {
                    EmployeeId = resource.UserId,
                    EmployeeName = resource.User.FullName,
                    ProjectId = allocation.ProjectId,
                    ProjectName = allocation.Project.Name,
                    Hours = entry is null ? 0 : (int)entry.Hours,
                    Status = FormatTimesheetStatus(timesheet, weekStart, today)
                });
            }
        }

        return new ManagerTeamTimesheetsResponse
        {
            WeekStartDate = weekStart.ToString("dd-MMM-yyyy"),
            Rows = rows
        };
    }

    public async Task<ManagerEmployeeTimesheetDetailDto> GetEmployeeTimesheetDetailAsync(
        int managerUserId,
        int employeeId,
        DateTime? weekStartDate,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var weekStart = WeekHelper.GetWeekStartDate(weekStartDate ?? DateTime.UtcNow.Date);
        var weekEnd = WeekHelper.GetWeekWorkingEndDate(weekStart);
        var today = DateTime.UtcNow.Date;
        if (!await _resourceRepository.IsAssignedToManagerAsync(employeeId, managerUserId, cancellationToken))
        {
            throw new BusinessValidationException("Employee not found on your team.");
        }

        var resource = await _resourceRepository.GetByUserIdWithDetailsAsync(employeeId, cancellationToken);
        if (resource is null || !resource.User.IsActive)
        {
            throw new BusinessValidationException("Employee not found on your team.");
        }

        var employeeAllocations = resource.Allocations
            .Where(allocation =>
                allocation.FromDate.Date <= weekEnd &&
                allocation.ToDate.Date >= weekStart)
            .OrderBy(allocation => allocation.Project.Name)
            .ToList();
        if (employeeAllocations.Count == 0)
        {
            throw new BusinessValidationException("Employee has no active allocations for the selected week.");
        }

        var timesheet = await _timesheetRepository.GetByUserIdForWeekAsync(
            employeeId,
            weekStart,
            cancellationToken);
        var employeeName = resource.User.FullName;
        var entries = employeeAllocations
            .Select(allocation =>
            {
                var entry = timesheet?.Entries.FirstOrDefault(item => item.ProjectId == allocation.ProjectId);
                return new ManagerEmployeeTimesheetEntryDto
                {
                    ProjectName = allocation.Project.Name,
                    Hours = entry is null ? 0 : (int)entry.Hours,
                    ActivityTags = string.IsNullOrWhiteSpace(entry?.ActivityTags)
                        ? "(none)"
                        : entry.ActivityTags
                };
            })
            .ToList();
        return new ManagerEmployeeTimesheetDetailDto
        {
            EmployeeId = employeeId,
            EmployeeName = employeeName,
            WeekStartDate = weekStart.ToString("dd-MMM-yyyy"),
            TotalHours = entries.Sum(entry => entry.Hours),
            Status = FormatTimesheetStatus(timesheet, weekStart, today),
            Entries = entries
        };
    }

    public async Task<IReadOnlyList<FrozenTimesheetItemDto>> GetFrozenTimesheetsAsync(
        int managerUserId,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var frozenTimesheets = await _timesheetRepository.GetFrozenTimesheetsForManagerAsync(
            managerUserId,
            cancellationToken);
        return frozenTimesheets
            .GroupBy(timesheet => timesheet.UserId)
            .OrderBy(group => group.First().Resource.User.FullName)
            .Select((group, index) => new FrozenTimesheetItemDto
            {
                RowNumber = index + 1,
                EmployeeId = group.Key,
                EmployeeName = group.First().Resource.User.FullName,
                FrozenWeekCount = group.Count(),
                Status = "FROZEN"
            })
            .ToList();
    }

    public async Task<string> RestoreFrozenTimesheetAsync(
        int managerUserId,
        RestoreFrozenTimesheetRequest request,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        if (request.EmployeeId <= 0)
        {
            throw new BusinessValidationException("Employee ID is required.");
        }

        if (!await _resourceRepository.IsAssignedToManagerAsync(
                request.EmployeeId,
                managerUserId,
                cancellationToken))
        {
            throw new BusinessValidationException("Employee not found on your team.");
        }

        var frozenTimesheets = await _timesheetRepository.GetBlockingFrozenTimesheetsForUserForUpdateAsync(
            request.EmployeeId,
            cancellationToken);
        if (frozenTimesheets.Count == 0)
        {
            throw new BusinessValidationException("No frozen timesheets were found for this employee.");
        }

        var resource = await _resourceRepository.GetByUserIdForUpdateAsync(request.EmployeeId, cancellationToken);
        if (resource is null || !resource.User.IsActive)
        {
            throw new BusinessValidationException("Employee not found on your team.");
        }

        foreach (var timesheet in frozenTimesheets)
        {
            timesheet.IsUnlockedByManager = true;
            timesheet.IsFrozen = false;
            timesheet.Status = TimesheetStatus.Pending;
        }

        resource.IsTimesheetAccessRestored = true;
        await _timesheetRepository.SaveChangesAsync(cancellationToken);
        var employeeName = frozenTimesheets[0].Resource?.User?.FullName ?? "employee";
        return frozenTimesheets.Count == 1
            ? $"Timesheet access restored for {employeeName}."
            : $"Timesheet access restored for {employeeName} ({frozenTimesheets.Count} frozen weeks cleared).";
    }

    private static string FormatTimesheetStatus(
        Timesheet? timesheet,
        DateTime weekStartDate,
        DateTime today)
    {
        return TimesheetWorkflowHelper.GetDisplayStatus(timesheet, weekStartDate, today);
    }
}
