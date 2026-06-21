using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRM.Api.Attributes;
using PRM.Api.Helpers;
using PRM.Business.Interfaces.Services;
using PRM.Models.DTOs.Auth;
using PRM.Models.DTOs.EmployeePortal;

namespace PRM.Api.Controllers;

[ApiController]
[Route("api/employee")]
[Authorize(Roles = "Employee")]
public class EmployeePortalController : PrmControllerBase
{
    private readonly IEmployeePortalService _employeePortalService;

    public EmployeePortalController(IEmployeePortalService employeePortalService)
    {
        _employeePortalService = employeePortalService;
    }

    [HttpGet("allocations")]
    public async Task<ActionResult<IReadOnlyList<EmployeeAllocationItemDto>>> GetMyAllocations(
        CancellationToken cancellationToken)
    {
        var allocations = await _employeePortalService.GetMyAllocationsAsync(
            CurrentUserId,
            cancellationToken);
        return Ok(allocations);
    }

    [HttpGet("timesheets/submit-preview")]
    public async Task<ActionResult<TimesheetSubmitPreviewResponse>> GetTimesheetSubmitPreview(
        [FromQuery] string? weekStart,
        CancellationToken cancellationToken)
    {
        var weekStartDate = WeekQueryParser.ParseOptional(weekStart);
        var preview = await _employeePortalService.GetTimesheetSubmitPreviewAsync(
            CurrentUserId,
            weekStartDate,
            cancellationToken);
        return Ok(preview);
    }

    [HttpPost("timesheets")]
    public async Task<ActionResult<ApiMessageResponse>> SubmitTimesheet(
        [FromBody] SubmitTimesheetRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _employeePortalService.SubmitTimesheetAsync(
            CurrentUserId,
            request,
            cancellationToken);
        return OkMessage(message);
    }

    [HttpGet("timesheets")]
    public async Task<ActionResult<IReadOnlyList<EmployeeTimesheetHistoryItemDto>>> GetMyTimesheets(
        CancellationToken cancellationToken)
    {
        var timesheets = await _employeePortalService.GetMyTimesheetsAsync(
            CurrentUserId,
            cancellationToken);
        return Ok(timesheets);
    }

    [HttpGet("timesheets/{timesheetId:int}")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<EmployeeTimesheetDetailDto>> GetTimesheetDetail(
        int timesheetId,
        CancellationToken cancellationToken)
    {
        var detail = await _employeePortalService.GetTimesheetDetailAsync(
            CurrentUserId,
            timesheetId,
            cancellationToken);
        return Ok(detail);
    }
}
