using PRM.Business.Helpers;
using PRM.Business.Interfaces.Repositories;
using PRM.Business.Interfaces.Services;
using PRM.Common.Exceptions;
using PRM.Common.Helpers;
using PRM.Models.DTOs.Manager;
using PRM.Models.Entities;
using PRM.Models.Enums;

namespace PRM.Business.Services.Manager;

public class ManagerAllocationService : IManagerAllocationService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IAllocationRepository _allocationRepository;
    private readonly IEmployeeStatusSchedulerService _employeeStatusSchedulerService;
    private readonly IPrmSchedulerService _prmSchedulerService;
    private readonly IManagerAccessValidator _accessValidator;

    public ManagerAllocationService(
        IResourceRepository resourceRepository,
        IProjectRepository projectRepository,
        IAllocationRepository allocationRepository,
        IEmployeeStatusSchedulerService employeeStatusSchedulerService,
        IPrmSchedulerService prmSchedulerService,
        IManagerAccessValidator accessValidator)
    {
        _resourceRepository = resourceRepository;
        _projectRepository = projectRepository;
        _allocationRepository = allocationRepository;
        _employeeStatusSchedulerService = employeeStatusSchedulerService;
        _prmSchedulerService = prmSchedulerService;
        _accessValidator = accessValidator;
    }

    public async Task<string> AllocateResourceAsync(
        int managerUserId,
        CreateAllocationRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await ValidateAllocationAsync(managerUserId, request, cancellationToken);
        if (!validation.IsValid)
        {
            throw new BusinessValidationException(
                "Total utilisation across overlapping allocations in the selected period cannot exceed 100%.");
        }

        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        await _accessValidator.GetTeamResourceOrThrowAsync(managerUserId, request.EmployeeId, cancellationToken);
        var fromDate = request.FromDate.Date;
        var toDate = request.ToDate.Date;
        var allocation = new Allocation
        {
            UserId = request.EmployeeId,
            ProjectId = request.ProjectId,
            UtilisationPercent = request.UtilisationPercent,
            FromDate = fromDate,
            ToDate = toDate
        };
        await _allocationRepository.AddAsync(allocation, cancellationToken);
        await _allocationRepository.SaveChangesAsync(cancellationToken);
        await _employeeStatusSchedulerService.RecomputeResourceStatusAsync(
            request.EmployeeId,
            cancellationToken: cancellationToken);
        await _prmSchedulerService.RecomputeProjectHealthAsync(
            request.ProjectId,
            cancellationToken);
        return "Resource allocated successfully.";
    }

    public async Task<EmployeeDrillDownDto> GetEmployeeDrillDownAsync(
        int managerUserId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var resource = await _resourceRepository.GetResourceForDrillDownAsync(
            employeeId,
            managerUserId,
            cancellationToken);
        if (resource is null)
        {
            throw new BusinessValidationException("Employee not found on your team.");
        }

        var today = DateTime.UtcNow.Date;
        var scheduledAllocations = resource.Allocations
            .Where(allocation => allocation.ToDate.Date > today)
            .OrderBy(allocation => allocation.Project.Name)
            .ToList();
        var usedPercent = resource.UtilisationPercent;
        return new EmployeeDrillDownDto
        {
            Id = resource.UserId,
            FullName = resource.User.FullName,
            Department = resource.User.Department,
            CurrentStatus = ManagerDisplayHelper.FormatCurrentStatus(usedPercent),
            ProfileSkills = ManagerDisplayHelper.FormatSkills(resource.Skills),
            ActiveAllocations = scheduledAllocations
                .Select(allocation => new EmployeeAllocationDetailDto
                {
                    ProjectName = allocation.Project.Name,
                    UtilisationPercent = allocation.UtilisationPercent,
                    FromDate = allocation.FromDate.ToString("dd-MMM-yy"),
                    ToDate = allocation.ToDate.ToString("dd-MMM-yy")
                })
                .ToList(),
            RecentActivityTags = ManagerDisplayHelper.GetRecentActivityTags(resource)
        };
    }

    public async Task<EmployeeUtilisationPreviewDto> GetEmployeeUtilisationPreviewAsync(
        int managerUserId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        var resource = await _accessValidator.GetTeamResourceOrThrowAsync(managerUserId, employeeId, cancellationToken);
        var today = DateTime.UtcNow.Date;
        var displayUtilisation = ResourceSchedulerHelper.ComputeUtilisationPercent(resource, today);
        return new EmployeeUtilisationPreviewDto
        {
            Id = resource.UserId,
            FullName = resource.User.FullName,
            CurrentUtilisationPercent = displayUtilisation,
            UtilisationNote = ManagerDisplayHelper.FormatUtilisationNote(displayUtilisation)
        };
    }

    public async Task<AllocationValidationDto> ValidateAllocationAsync(
        int managerUserId,
        CreateAllocationRequest request,
        CancellationToken cancellationToken = default)
    {
        _accessValidator.ValidateAllocationRequest(request);
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var resource = await _accessValidator.GetTeamResourceOrThrowAsync(
            managerUserId,
            request.EmployeeId,
            cancellationToken);
        await _accessValidator.ValidateProjectForAllocationAsync(request, managerUserId, cancellationToken);
        var fromDate = request.FromDate.Date;
        var toDate = request.ToDate.Date;
        var existingOnProject = await _allocationRepository.GetOverlappingAllocationOnProjectAsync(
            request.EmployeeId,
            request.ProjectId,
            fromDate,
            toDate,
            cancellationToken);
        if (existingOnProject is not null)
        {
            throw new BusinessValidationException(
                $"Employee already has a {existingOnProject.UtilisationPercent}% allocation on " +
                $"{existingOnProject.Project.Name} from " +
                $"{existingOnProject.FromDate:dd-MMM-yyyy} to {existingOnProject.ToDate:dd-MMM-yyyy}.");
        }

        var currentUtilisation = await _allocationRepository.GetOverlappingUtilisationTotalAsync(
            request.EmployeeId,
            fromDate,
            toDate,
            excludeProjectId: request.ProjectId,
            cancellationToken: cancellationToken);
        var totalUtilisation = currentUtilisation + request.UtilisationPercent;
        return new AllocationValidationDto
        {
            EmployeeName = resource.User.FullName,
            CurrentUtilisation = currentUtilisation,
            ProposedUtilisation = request.UtilisationPercent,
            TotalUtilisation = totalUtilisation,
            IsValid = totalUtilisation <= 100
        };
    }

    public async Task<IReadOnlyList<ProjectAllocationListItemDto>> GetProjectActiveAllocationsAsync(
        int managerUserId,
        int projectId,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var project = await _projectRepository.GetByIdForManagerAsync(projectId, managerUserId, cancellationToken);
        if (project is null)
        {
            throw new BusinessValidationException("Project not found or not assigned to you.");
        }

        var allocations = await _allocationRepository.GetActiveByProjectIdAsync(projectId, cancellationToken);
        return allocations
            .Select((allocation, index) => new ProjectAllocationListItemDto
            {
                Id = allocation.Id,
                RowNumber = index + 1,
                EmployeeName = allocation.Resource.User.FullName,
                UtilisationPercent = allocation.UtilisationPercent,
                FromDate = allocation.FromDate.ToString("dd-MMM-yy"),
                ToDate = allocation.ToDate.ToString("dd-MMM-yy")
            })
            .ToList();
    }

    public async Task<string> EndAllocationAsync(
        int managerUserId,
        int allocationId,
        CancellationToken cancellationToken = default)
    {
        await _accessValidator.ValidateManagerUserAsync(managerUserId, cancellationToken);
        var allocation = await _allocationRepository.GetByIdForUpdateAsync(allocationId, cancellationToken);
        if (allocation is null)
        {
            throw new BusinessValidationException("Allocation not found.");
        }

        if (allocation.Project.ManagerId != managerUserId)
        {
            throw new BusinessValidationException("You can only end allocations on your own projects.");
        }

        if (!UserRoleHelper.HasRole(allocation.Resource.User, ApplicationRole.Employee))
        {
            throw new BusinessValidationException("Only employee allocations can be ended.");
        }

        var today = DateTime.UtcNow.Date;
        if (!AllocationDateRules.IsScheduled(allocation.ToDate, today))
        {
            throw new BusinessValidationException("Allocation is already ended.");
        }

        allocation.ToDate = today;
        await _employeeStatusSchedulerService.RecomputeResourceStatusAsync(
            allocation.UserId,
            allocation.Id,
            cancellationToken);
        await _allocationRepository.SaveChangesAsync(cancellationToken);
        await _prmSchedulerService.RecomputeProjectHealthAsync(
            allocation.ProjectId,
            cancellationToken);
        return
            $"Allocation ended. {allocation.Resource.User.FullName} freed from {allocation.Project.Name} " +
            $"as of {today:dd-MMM-yyyy}.";
    }
}
