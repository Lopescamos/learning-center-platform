using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using pc27426u20241d958.API.Agency.Domain.Model;
using pc27426u20241d958.API.Agency.Domain.Model.Aggregates;
using pc27426u20241d958.API.Shared.Application.Model;
using pc27426u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using pc27426u20241d958.API.Shared.Resources.Errors;

namespace pc27426u20241d958.API.Agency.Interfaces.Rest.Transform;

/// <summary>Converts Agency results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class AgencyActionResultAssembler
{
    private static int ToStatusCode(AgencyError error) => error switch
    {
        AgencyError.DuplicateAgentContact => StatusCodes.Status409Conflict,
        AgencyError.InvalidEmailAddress => StatusCodes.Status400BadRequest,
        AgencyError.InvalidPhoneNumber => StatusCodes.Status400BadRequest,
        AgencyError.PhoneLimitExceeded => StatusCodes.Status409Conflict,
        AgencyError.ActiveAgentLimitExceeded => StatusCodes.Status409Conflict,
        AgencyError.AgentNotFound => StatusCodes.Status404NotFound,
        AgencyError.OperationCancelled => StatusCodes.Status409Conflict,
        AgencyError.DatabaseError => StatusCodes.Status500InternalServerError,
        AgencyError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a create agent result into an action result.</summary>
    public static IActionResult ToActionResultFromCreateAgentResult(
        ControllerBase controller,
        Result<Agent> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Agent, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((AgencyError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
