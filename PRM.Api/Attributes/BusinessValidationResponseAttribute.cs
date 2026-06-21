namespace PRM.Api.Attributes;

public enum BusinessValidationResponseType
{
    BadRequest = 400,
    NotFound = 404,
    Unauthorized = 401
}

/// <summary>
/// Maps <see cref="PRM.Common.Exceptions.BusinessValidationException"/> to a specific HTTP status for an action or controller.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
public sealed class BusinessValidationResponseAttribute : Attribute
{
    public BusinessValidationResponseAttribute(BusinessValidationResponseType responseType)
    {
        ResponseType = responseType;
    }

    public BusinessValidationResponseType ResponseType { get; }
}
