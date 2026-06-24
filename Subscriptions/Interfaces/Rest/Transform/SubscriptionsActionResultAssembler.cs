using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730pc2u20241d958.API.Shared.Application.Model;
using si730pc2u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730pc2u20241d958.API.Shared.Resources.Errors;
using si730pc2u20241d958.API.Subscriptions.Domain.Model;
using si730pc2u20241d958.API.Subscriptions.Domain.Model.Aggregates;

namespace si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Transform;

/// <summary>Converts Plan operation results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class SubscriptionsActionResultAssembler
{
    private static int ToStatusCode(SubscriptionsError error) => error switch
    {
        SubscriptionsError.PlanNotFound => StatusCodes.Status404NotFound,
        SubscriptionsError.DuplicatePlanName => StatusCodes.Status409Conflict,
        SubscriptionsError.InvalidMaxUsers => StatusCodes.Status400BadRequest,
        SubscriptionsError.InvalidIsDefault => StatusCodes.Status400BadRequest,
        SubscriptionsError.DuplicateDefaultPlan => StatusCodes.Status409Conflict,
        SubscriptionsError.InvalidMonetizationStrategy => StatusCodes.Status400BadRequest,
        SubscriptionsError.OperationCancelled => StatusCodes.Status409Conflict,
        SubscriptionsError.DatabaseError => StatusCodes.Status500InternalServerError,
        SubscriptionsError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a create Plan result to an action result.</summary>
    /// <param name="controller">The calling controller.</param>
    /// <param name="result">The operation result.</param>
    /// <param name="errorLocalizer">Localizer for error messages.</param>
    /// <param name="problemDetailsFactory">Factory for problem details responses.</param>
    /// <param name="successAction">Action executed on success.</param>
    /// <returns>An <see cref="IActionResult"/>.</returns>
    public static IActionResult ToActionResultFromCreatePlanResult(
        ControllerBase controller,
        Result<Plan> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Plan, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((SubscriptionsError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
