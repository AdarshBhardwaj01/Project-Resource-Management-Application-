using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRM.Api.Attributes;
using PRM.Business.Interfaces.Services;
using PRM.Models.DTOs.Auth;
using PRM.Models.DTOs.Projects;

namespace PRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ProjectsController : PrmControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiMessageResponse>> CreateProject(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _projectService.CreateProjectAsync(request, cancellationToken);
        return OkMessage(message);
    }

    [HttpGet]
    public async Task<ActionResult<ProjectListResponse>> GetAllProjects(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var response = await _projectService.GetAllProjectsAsync(status, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<ProjectDetailDto>> GetProject(int id, CancellationToken cancellationToken)
    {
        var project = await _projectService.GetProjectAsync(id, cancellationToken);
        return Ok(project);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiMessageResponse>> UpdateProject(
        int id,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _projectService.UpdateProjectAsync(id, request, cancellationToken);
        return OkMessage(message);
    }

    [HttpPost("{id:int}/milestones")]
    public async Task<ActionResult<ApiMessageResponse>> AddMilestone(
        int id,
        [FromBody] CreateMilestoneRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _projectService.AddMilestoneAsync(id, request, cancellationToken);
        return OkMessage(message);
    }

    [HttpPut("{id:int}/milestones/{milestoneId:int}")]
    public async Task<ActionResult<ApiMessageResponse>> UpdateMilestone(
        int id,
        int milestoneId,
        [FromBody] UpdateMilestoneRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _projectService.UpdateMilestoneAsync(id, milestoneId, request, cancellationToken);
        return OkMessage(message);
    }
}
