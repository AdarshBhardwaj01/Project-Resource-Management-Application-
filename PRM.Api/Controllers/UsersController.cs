using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRM.Api.Attributes;
using PRM.Business.Interfaces.Services;
using PRM.Models.DTOs.Auth;
using PRM.Models.DTOs.Users;

namespace PRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsersController : PrmControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<ActionResult<CreateUserResponse>> CreateUser(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _userService.CreateUserAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<UserListResponse>> GetAllUsers(CancellationToken cancellationToken)
    {
        var response = await _userService.GetAllUsersAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet("{usernameOrId}")]
    [BusinessValidationResponse(BusinessValidationResponseType.NotFound)]
    public async Task<ActionResult<UserDetailDto>> GetUser(
        string usernameOrId,
        CancellationToken cancellationToken)
    {
        var user = await _userService.GetUserAsync(usernameOrId, cancellationToken);
        return Ok(user);
    }

    [HttpPut("{usernameOrId}/reset-password")]
    public async Task<ActionResult<ApiMessageResponse>> ResetPassword(
        string usernameOrId,
        [FromBody] ResetUserPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _userService.ResetPasswordAsync(usernameOrId, request, cancellationToken);
        return OkMessage(message);
    }

    [HttpPut("{usernameOrId}/deactivate")]
    public async Task<ActionResult<ApiMessageResponse>> DeactivateUser(
        string usernameOrId,
        CancellationToken cancellationToken)
    {
        var message = await _userService.DeactivateUserAsync(usernameOrId, CurrentUserId, cancellationToken);
        return OkMessage(message);
    }

    [HttpPut("{userId:int}/reactivate")]
    public async Task<ActionResult<ApiMessageResponse>> ReactivateUser(
        int userId,
        CancellationToken cancellationToken)
    {
        var message = await _userService.ReactivateUserAsync(userId, cancellationToken);
        return OkMessage(message);
    }
}
