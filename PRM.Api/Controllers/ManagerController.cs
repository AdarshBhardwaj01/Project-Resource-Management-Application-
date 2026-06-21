using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRM.Api.Attributes;
using PRM.Api.Helpers;
using PRM.Business.Interfaces.Services;
using PRM.Models.DTOs.Auth;
using PRM.Models.DTOs.Manager;

namespace PRM.Api.Controllers;

[ApiController]
[Route("api/manager")]
[Authorize(Roles = "Manager")]
public class ManagerController : PrmControllerBase
{
    private readonly IManagerService _managerService;

    public ManagerController(IManagerService managerService)
    {
        _managerService = managerService;
    }

    [HttpGet("resource-dashboard")]
    public async Task<ActionResult<ResourceDashboardResponse>> GetResourceDashboard(
        CancellationToken cancellationToken)
    {
        var response = await _managerService.GetResourceDashboardAsync(CurrentUserId, cancellationToken);
        return Ok(response);
    }

    [HttpGet("projects")]
    public async Task<ActionResult<IReadOnlyList<ManagerProjectItemDto>>> GetMyProjects(
        CancellationToken cancellationToken)
    {
        var projects = await _managerService.GetMyProjectsAsync(CurrentUserId, cancellationToken);
        return Ok(projects);
    }

    [HttpGet("projects/{projectId:int}")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<ManagerProjectDetailDto>> GetMyProjectDetail(
        int projectId,
        CancellationToken cancellationToken)
    {
        var project = await _managerService.GetMyProjectDetailAsync(
            CurrentUserId,
            projectId,
            cancellationToken);
        return Ok(project);
    }

    [HttpPost("allocations")]
    public async Task<ActionResult<ApiMessageResponse>> AllocateResource(
        [FromBody] CreateAllocationRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _managerService.AllocateResourceAsync(
            CurrentUserId,
            request,
            cancellationToken);
        return OkMessage(message);
    }

    [HttpGet("employees/{id:int}")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<EmployeeDrillDownDto>> GetEmployeeDrillDown(
        int id,
        CancellationToken cancellationToken)
    {
        var employee = await _managerService.GetEmployeeDrillDownAsync(CurrentUserId, id, cancellationToken);
        return Ok(employee);
    }

    [HttpGet("employees/{id:int}/utilisation-preview")]
    public async Task<ActionResult<EmployeeUtilisationPreviewDto>> GetEmployeeUtilisationPreview(
        int id,
        CancellationToken cancellationToken)
    {
        var preview = await _managerService.GetEmployeeUtilisationPreviewAsync(
            CurrentUserId,
            id,
            cancellationToken);
        return Ok(preview);
    }

    [HttpPost("allocations/validate")]
    public async Task<ActionResult<AllocationValidationDto>> ValidateAllocation(
        [FromBody] CreateAllocationRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _managerService.ValidateAllocationAsync(
            CurrentUserId,
            request,
            cancellationToken);
        return Ok(validation);
    }

    [HttpGet("projects/{projectId:int}/allocations")]
    public async Task<ActionResult<IReadOnlyList<ProjectAllocationListItemDto>>> GetProjectActiveAllocations(
        int projectId,
        CancellationToken cancellationToken)
    {
        var allocations = await _managerService.GetProjectActiveAllocationsAsync(
            CurrentUserId,
            projectId,
            cancellationToken);
        return Ok(allocations);
    }

    [HttpPut("allocations/{id:int}/end")]
    public async Task<ActionResult<ApiMessageResponse>> EndAllocation(
        int id,
        CancellationToken cancellationToken)
    {
        var message = await _managerService.EndAllocationAsync(
            CurrentUserId,
            id,
            cancellationToken);
        return OkMessage(message);
    }

    [HttpGet("timesheets")]
    public async Task<ActionResult<ManagerTeamTimesheetsResponse>> GetTeamTimesheets(
        [FromQuery] string? weekStart,
        CancellationToken cancellationToken)
    {
        var weekStartDate = WeekQueryParser.ParseOptional(weekStart);
        var response = await _managerService.GetTeamTimesheetsAsync(
            CurrentUserId,
            weekStartDate,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("timesheets/employees/{employeeId:int}")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<ManagerEmployeeTimesheetDetailDto>> GetEmployeeTimesheetDetail(
        int employeeId,
        [FromQuery] string? weekStart,
        CancellationToken cancellationToken)
    {
        var weekStartDate = WeekQueryParser.ParseOptional(weekStart);
        var response = await _managerService.GetEmployeeTimesheetDetailAsync(
            CurrentUserId,
            employeeId,
            weekStartDate,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("timesheets/frozen")]
    public async Task<ActionResult<IReadOnlyList<FrozenTimesheetItemDto>>> GetFrozenTimesheets(
        CancellationToken cancellationToken)
    {
        var response = await _managerService.GetFrozenTimesheetsAsync(
            CurrentUserId,
            cancellationToken);
        return Ok(response);
    }

    [HttpPost("timesheets/frozen/restore")]
    public async Task<ActionResult<ApiMessageResponse>> RestoreFrozenTimesheet(
        [FromBody] RestoreFrozenTimesheetRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _managerService.RestoreFrozenTimesheetAsync(
            CurrentUserId,
            request,
            cancellationToken);
        return OkMessage(message);
    }

    [HttpPost("ai/skill-match")]
    public async Task<ActionResult<SkillMatchResponse>> GetSkillMatch(
        [FromBody] SkillMatchRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _managerService.GetSkillMatchAsync(
            CurrentUserId,
            request,
            cancellationToken);
        return Ok(response);
    }

    [HttpPost("ai/team-build")]
    public async Task<ActionResult<TeamBuildResponse>> BuildTeam(
        [FromBody] TeamBuildRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _managerService.BuildTeamAsync(
            CurrentUserId,
            request,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("ai/projects/{projectId:int}/risk-summary")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<ProjectRiskSummaryResponse>> GetProjectRiskSummary(
        int projectId,
        CancellationToken cancellationToken)
    {
        var response = await _managerService.GetProjectRiskSummaryAsync(
            CurrentUserId,
            projectId,
            cancellationToken);
        return Ok(response);
    }
}
