using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRM.Api.Attributes;
using PRM.Business.Interfaces.Services;
using PRM.Models.DTOs.Auth;

namespace PRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : PrmControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [BusinessValidationResponse(BusinessValidationResponseType.Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _authService.LoginAsync(request, cancellationToken);
        return Ok(response);
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiMessageResponse>> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var message = await _authService.ChangePasswordAsync(CurrentUserId, request, cancellationToken);
        return OkMessage(message);
    }
}
