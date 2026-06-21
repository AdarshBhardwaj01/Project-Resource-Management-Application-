using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRM.Api.Attributes;
using PRM.Business.Interfaces.Services;
using PRM.Models.DTOs.Auth;
using PRM.Models.DTOs.Resources;

namespace PRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class EmployeesController : PrmControllerBase
{
    private readonly IResourceService _resourceService;

    public EmployeesController(IResourceService resourceService)
    {
        _resourceService = resourceService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiMessageResponse>> CreateEmployee(
        [FromBody] CreateResourceRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _resourceService.CreateResourceAsync(request, cancellationToken);
        return OkMessage(message);
    }

    [HttpGet]
    public async Task<ActionResult<ResourceListResponse>> GetAllEmployees(
        [FromQuery] string? status,
        [FromQuery] string? department,
        CancellationToken cancellationToken)
    {
        var response = await _resourceService.GetAllResourcesAsync(status, department, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<ResourceDetailDto>> GetEmployee(int id, CancellationToken cancellationToken)
    {
        var resource = await _resourceService.GetResourceAsync(id, cancellationToken);
        return Ok(resource);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiMessageResponse>> UpdateEmployee(
        int id,
        [FromBody] UpdateResourceRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _resourceService.UpdateResourceAsync(id, request, cancellationToken);
        return OkMessage(message);
    }

    [HttpPut("{id:int}/deactivate")]
    public async Task<ActionResult<ApiMessageResponse>> DeactivateEmployee(int id, CancellationToken cancellationToken)
    {
        var message = await _resourceService.DeactivateResourceAsync(id, cancellationToken);
        return OkMessage(message);
    }

    [HttpGet("{id:int}/skills")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<IReadOnlyList<ResourceSkillDto>>> GetEmployeeSkills(
        int id,
        CancellationToken cancellationToken)
    {
        var skills = await _resourceService.GetResourceSkillsAsync(id, cancellationToken);
        return Ok(skills);
    }

    [HttpPost("{id:int}/skills")]
    public async Task<ActionResult<ApiMessageResponse>> AddEmployeeSkill(
        int id,
        [FromBody] AddResourceSkillRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _resourceService.AddResourceSkillAsync(id, request, cancellationToken);
        return OkMessage(message);
    }

    [HttpPut("{id:int}/skills/{skillId:int}")]
    public async Task<ActionResult<ApiMessageResponse>> UpdateEmployeeSkill(
        int id,
        int skillId,
        [FromBody] UpdateResourceSkillRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _resourceService.UpdateResourceSkillAsync(id, skillId, request, cancellationToken);
        return OkMessage(message);
    }

    [HttpDelete("{id:int}/skills/{skillId:int}")]
    public async Task<ActionResult<ApiMessageResponse>> RemoveEmployeeSkill(
        int id,
        int skillId,
        CancellationToken cancellationToken)
    {
        var message = await _resourceService.RemoveResourceSkillAsync(id, skillId, cancellationToken);
        return OkMessage(message);
    }

    [HttpPut("assign-manager")]
    public async Task<ActionResult<ApiMessageResponse>> AssignManager(
        [FromBody] AssignManagerRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _resourceService.AssignManagerAsync(request, cancellationToken);
        return OkMessage(message);
    }
}
