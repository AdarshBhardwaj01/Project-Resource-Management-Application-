using PRM.Business.Interfaces.Services;
using PRM.Business.Services.Manager;
using PRM.Models.DTOs.Manager;

namespace PRM.Business.Services;

/// <summary>
/// Facade delegating to focused manager sub-services.
/// </summary>
public class ManagerService : IManagerService
{
    private readonly ManagerDashboardService _dashboardService;
    private readonly ManagerProjectQueryService _projectQueryService;
    private readonly ManagerSkillMatchService _skillMatchService;
    private readonly ManagerTeamBuildService _teamBuildService;
    private readonly IManagerAllocationService _allocationService;
    private readonly IManagerTimesheetService _timesheetService;

    public ManagerService(
        ManagerDashboardService dashboardService,
        ManagerProjectQueryService projectQueryService,
        ManagerSkillMatchService skillMatchService,
        ManagerTeamBuildService teamBuildService,
        IManagerAllocationService allocationService,
        IManagerTimesheetService timesheetService)
    {
        _dashboardService = dashboardService;
        _projectQueryService = projectQueryService;
        _skillMatchService = skillMatchService;
        _teamBuildService = teamBuildService;
        _allocationService = allocationService;
        _timesheetService = timesheetService;
    }

    public Task<ResourceDashboardResponse> GetResourceDashboardAsync(
        int managerUserId,
        CancellationToken cancellationToken = default)
        => _dashboardService.GetDashboardAsync(managerUserId, cancellationToken);

    public Task<IReadOnlyList<ManagerProjectItemDto>> GetMyProjectsAsync(
        int managerUserId,
        CancellationToken cancellationToken = default)
        => _projectQueryService.GetProjectsAsync(managerUserId, cancellationToken);

    public Task<ManagerProjectDetailDto> GetMyProjectDetailAsync(
        int managerUserId,
        int projectId,
        CancellationToken cancellationToken = default)
        => _projectQueryService.GetProjectDetailAsync(managerUserId, projectId, cancellationToken);

    public Task<string> AllocateResourceAsync(
        int managerUserId,
        CreateAllocationRequest request,
        CancellationToken cancellationToken = default)
        => _allocationService.AllocateResourceAsync(managerUserId, request, cancellationToken);

    public Task<EmployeeDrillDownDto> GetEmployeeDrillDownAsync(
        int managerUserId,
        int employeeId,
        CancellationToken cancellationToken = default)
        => _allocationService.GetEmployeeDrillDownAsync(managerUserId, employeeId, cancellationToken);

    public Task<EmployeeUtilisationPreviewDto> GetEmployeeUtilisationPreviewAsync(
        int managerUserId,
        int employeeId,
        CancellationToken cancellationToken = default)
        => _allocationService.GetEmployeeUtilisationPreviewAsync(managerUserId, employeeId, cancellationToken);

    public Task<AllocationValidationDto> ValidateAllocationAsync(
        int managerUserId,
        CreateAllocationRequest request,
        CancellationToken cancellationToken = default)
        => _allocationService.ValidateAllocationAsync(managerUserId, request, cancellationToken);

    public Task<IReadOnlyList<ProjectAllocationListItemDto>> GetProjectActiveAllocationsAsync(
        int managerUserId,
        int projectId,
        CancellationToken cancellationToken = default)
        => _allocationService.GetProjectActiveAllocationsAsync(managerUserId, projectId, cancellationToken);

    public Task<string> EndAllocationAsync(
        int managerUserId,
        int allocationId,
        CancellationToken cancellationToken = default)
        => _allocationService.EndAllocationAsync(managerUserId, allocationId, cancellationToken);

    public Task<ManagerTeamTimesheetsResponse> GetTeamTimesheetsAsync(
        int managerUserId,
        DateTime? weekStartDate,
        CancellationToken cancellationToken = default)
        => _timesheetService.GetTeamTimesheetsAsync(managerUserId, weekStartDate, cancellationToken);

    public Task<ManagerEmployeeTimesheetDetailDto> GetEmployeeTimesheetDetailAsync(
        int managerUserId,
        int employeeId,
        DateTime? weekStartDate,
        CancellationToken cancellationToken = default)
        => _timesheetService.GetEmployeeTimesheetDetailAsync(
            managerUserId,
            employeeId,
            weekStartDate,
            cancellationToken);

    public Task<IReadOnlyList<FrozenTimesheetItemDto>> GetFrozenTimesheetsAsync(
        int managerUserId,
        CancellationToken cancellationToken = default)
        => _timesheetService.GetFrozenTimesheetsAsync(managerUserId, cancellationToken);

    public Task<string> RestoreFrozenTimesheetAsync(
        int managerUserId,
        RestoreFrozenTimesheetRequest request,
        CancellationToken cancellationToken = default)
        => _timesheetService.RestoreFrozenTimesheetAsync(managerUserId, request, cancellationToken);

    public Task<SkillMatchResponse> GetSkillMatchAsync(
        int managerUserId,
        SkillMatchRequest request,
        CancellationToken cancellationToken = default)
        => _skillMatchService.GetSkillMatchAsync(managerUserId, request, cancellationToken);

    public async Task<ProjectRiskSummaryResponse> GetProjectRiskSummaryAsync(
        int managerUserId,
        int projectId,
        CancellationToken cancellationToken = default)
    {
        var project = await _projectQueryService.GetProjectDetailAsync(
            managerUserId,
            projectId,
            cancellationToken);
        return await _skillMatchService.GetProjectRiskSummaryAsync(managerUserId, project, cancellationToken);
    }

    public Task<TeamBuildResponse> BuildTeamAsync(
        int managerUserId,
        TeamBuildRequest request,
        CancellationToken cancellationToken = default)
        => _teamBuildService.BuildTeamAsync(managerUserId, request, cancellationToken);
}
