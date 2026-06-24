using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730pc2u20241d958.API.Shared.Resources;
using si730pc2u20241d958.API.Shared.Resources.Errors;

namespace si730pc2u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>
/// Factory for creating RFC-7807 problem details HTTP responses.
/// Used by every BoundedContextActionResultAssembler to convert errors into HTTP responses.
/// </summary>
/// <remarks>Author Name</remarks>
public class ProblemDetailsFactory
{
    private readonly Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory _inner;
    private readonly IStringLocalizer<CommonMessages> _commonLocalizer;
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer;

    public ProblemDetailsFactory(
        IStringLocalizer<ErrorMessages> errorLocalizer,
        IStringLocalizer<CommonMessages> commonLocalizer,
        Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory inner)
    {
        _errorLocalizer  = errorLocalizer;
        _commonLocalizer = commonLocalizer;
        _inner           = inner;
    }

    /// <summary>Creates a problem details action result from an error enum and detail message.</summary>
    /// <param name="controller">The calling controller.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <param name="errorEnum">The domain error enum value (used for the title).</param>
    /// <param name="detailMessage">The detail message (localized error text).</param>
    /// <returns>An <see cref="IActionResult"/> with RFC-7807 problem details body.</returns>
    public IActionResult CreateProblemDetails(
        ControllerBase controller,
        int statusCode,
        Enum? errorEnum,
        string detailMessage)
    {
        var title = errorEnum != null
            ? _errorLocalizer[$"{errorEnum}"]
            : _commonLocalizer["GenericError"];

        var pd = _inner.CreateProblemDetails(
            controller.HttpContext, statusCode, title, detail: detailMessage)
            ?? new Microsoft.AspNetCore.Mvc.ProblemDetails();

        pd.Title    = title;
        pd.Detail   = detailMessage;
        pd.Status   = statusCode;
        pd.Instance = controller.HttpContext.Request.Path;

        return controller.StatusCode(statusCode, pd);
    }
}
