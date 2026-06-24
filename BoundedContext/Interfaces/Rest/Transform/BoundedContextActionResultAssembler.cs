using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730pc2u20241d958.API.BoundedContext.Domain.Model;
using si730pc2u20241d958.API.BoundedContext.Domain.Model.Aggregates;
using si730pc2u20241d958.API.Shared.Application.Model;
using si730pc2u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730pc2u20241d958.API.Shared.Resources.Errors;

namespace si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Transform;

/// <summary>
/// Converts BoundedContext operation results into HTTP action results.
/// Maps each <see cref="BoundedContextError"/> to the correct HTTP status code.
/// </summary>
/// <remarks>Author Name</remarks>
public static class BoundedContextActionResultAssembler
{
    private static int ToStatusCode(BoundedContextError error) => error switch
    {
        BoundedContextError.AggregateNotFound      => StatusCodes.Status404NotFound,
        BoundedContextError.DuplicateName          => StatusCodes.Status409Conflict,
        BoundedContextError.DuplicateCombo         => StatusCodes.Status409Conflict,
        BoundedContextError.InvalidQuantity        => StatusCodes.Status400BadRequest,
        BoundedContextError.InvalidFlag            => StatusCodes.Status400BadRequest,
        BoundedContextError.InvalidCategory        => StatusCodes.Status400BadRequest,
        BoundedContextError.SingleDefaultViolation => StatusCodes.Status409Conflict,
        BoundedContextError.LimitExceeded          => StatusCodes.Status409Conflict,
        BoundedContextError.ActiveLimitExceeded    => StatusCodes.Status409Conflict,
        BoundedContextError.InvalidRequestedAt     => StatusCodes.Status400BadRequest,
        BoundedContextError.InvalidEmail           => StatusCodes.Status400BadRequest,
        BoundedContextError.InvalidPhone           => StatusCodes.Status400BadRequest,
        BoundedContextError.OperationCancelled     => StatusCodes.Status409Conflict,
        BoundedContextError.DatabaseError          => StatusCodes.Status500InternalServerError,
        BoundedContextError.InternalServerError    => StatusCodes.Status500InternalServerError,
        _                                          => StatusCodes.Status400BadRequest
    };

    /// <summary>
    /// Converts a create Aggregate result to an HTTP action result.
    /// Returns 201 on success or a RFC-7807 problem details response on failure.
    /// </summary>
    public static IActionResult ToActionResultFromCreateAggregateResult(
        ControllerBase controller,
        Result<Aggregate> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Aggregate, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((BoundedContextError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
