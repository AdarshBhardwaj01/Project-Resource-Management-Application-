using PRM.Business.Formatters;
using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Common.Constants;
using PRM.Common.Exceptions;
using PRM.Common.Helpers;
using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;
using PRM.Models.Enums;

namespace PRM.Business.Services.Manager;

public class ManagerProjectQueryService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IManagerAccessValidator _accessValidator;

    public ManagerProjectQueryService(
        IProjectRepository projectRepository,
        IManagerAccessValidator accessValidator)
    {
        _projectRepository = projectRepository;
        _accessValidator = accessValidator;
    }

    public async Task<IReadOnlyList<ManagerProjectItemDto>> GetProjectsAsync(
        int managerUserId,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var projects = await _projectRepository.GetByManagerIdWithDetailsAsync(managerUserId, cancellationToken);
        return projects
            .Select((project, index) => new ManagerProjectItemDto
            {
                Id = project.Id,
                RowNumber = index + 1,
                Name = project.Name,
                Status = DisplayFormatters.FormatProjectStatus(project.Status),
                StartDate = DisplayFormatters.FormatShortDate(project.StartDate),
                EndDate = DisplayFormatters.FormatShortDate(project.EndDate),
                HealthStatus = DisplayFormatters.FormatProjectHealthStatus(project.HealthStatus)
            })
            .ToList();
    }

    public async Task<ManagerProjectDetailDto> GetProjectDetailAsync(
        int managerUserId,
        int projectId,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var project = await _projectRepository.GetByIdForManagerWithDetailsAsync(
            projectId,
            managerUserId,
            cancellationToken);
        if (project is null)
        {
            throw new BusinessValidationException("Project not found or not assigned to you.");
        }

        var today = DateTime.UtcNow.Date;
        var milestones = project.Milestones
            .OrderBy(milestone => milestone.SortOrder)
            .ThenBy(milestone => milestone.DueDate)
            .ToList();
        var allocations = ProjectRiskFlagBuilder.GetScheduledAllocations(project, today);
        return new ManagerProjectDetailDto
        {
            Id = project.Id,
            Name = project.Name,
            HealthStatus = DisplayFormatters.FormatProjectHealthStatus(project.HealthStatus),
            RiskFlags = ProjectRiskFlagBuilder.Build(project, allocations, today),
            Milestones = milestones
                .Select((milestone, index) => MapMilestone(milestone, index + 1, today))
                .ToList(),
            Allocations = allocations
                .Select(allocation => new ManagerProjectAllocationDto
                {
                    EmployeeName = allocation.Resource.User.FullName,
                    UtilisationPercent = allocation.UtilisationPercent,
                    FromDate = DisplayFormatters.FormatShortDate(allocation.FromDate),
                    ToDate = DisplayFormatters.FormatShortDate(allocation.ToDate)
                })
                .ToList()
        };
    }

    private static ManagerProjectMilestoneDto MapMilestone(Milestone milestone, int rowNumber, DateTime today)
    {
        var isOverdue = milestone.DueDate.Date < today && milestone.Status != MilestoneStatus.Done;
        var status = DisplayFormatters.FormatMilestoneStatus(milestone.Status);
        if (isOverdue)
        {
            status += " OVERDUE ⚠";
        }

        return new ManagerProjectMilestoneDto
        {
            RowNumber = rowNumber,
            Title = milestone.Title,
            DueDate = DisplayFormatters.FormatShortDate(milestone.DueDate),
            Status = status
        };
    }
}
