using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using PRM.Api.Attributes;
using PRM.Common.Exceptions;
using PRM.Models.DTOs.Auth;

namespace PRM.Api.Filters;

/// <summary>
/// Cross-cutting exception handler (Open/Closed Principle) — controllers stay free of repetitive try/catch blocks.
/// </summary>
public sealed class BusinessValidationExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not BusinessValidationException validationException)
        {
            return;
        }

        var responseType = ResolveResponseType(context);
        context.Result = new ObjectResult(new ApiErrorResponse { Message = validationException.Message })
        {
            StatusCode = (int)responseType
        };
        context.ExceptionHandled = true;
    }

    private static BusinessValidationResponseType ResolveResponseType(ExceptionContext context)
    {
        if (context.ActionDescriptor is not ControllerActionDescriptor descriptor)
        {
            return BusinessValidationResponseType.BadRequest;
        }

        var methodAttribute = descriptor.MethodInfo
            .GetCustomAttributes(typeof(BusinessValidationResponseAttribute), inherit: true)
            .OfType<BusinessValidationResponseAttribute>()
            .FirstOrDefault();

        if (methodAttribute is not null)
        {
            return methodAttribute.ResponseType;
        }

        var controllerAttribute = descriptor.ControllerTypeInfo
            .GetCustomAttributes(typeof(BusinessValidationResponseAttribute), inherit: true)
            .OfType<BusinessValidationResponseAttribute>()
            .FirstOrDefault();

        return controllerAttribute?.ResponseType ?? BusinessValidationResponseType.BadRequest;
    }
}
