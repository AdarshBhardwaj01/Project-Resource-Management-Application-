using Microsoft.AspNetCore.Mvc;
using PRM.Api.Extensions;
using PRM.Models.DTOs.Auth;

namespace PRM.Api.Controllers;

public abstract class PrmControllerBase : ControllerBase
{
    protected int CurrentUserId => User.GetCurrentUserId();

    protected ActionResult<ApiMessageResponse> OkMessage(string message) =>
        Ok(new ApiMessageResponse { Message = message });
}
