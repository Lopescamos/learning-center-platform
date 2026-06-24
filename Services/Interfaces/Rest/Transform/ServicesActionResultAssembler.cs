using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using pc27414u20241d958.API.Services.Domain.Model;
using pc27414u20241d958.API.Services.Domain.Model.Aggregates;
using pc27414u20241d958.API.Shared.Application.Model;
using pc27414u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using pc27414u20241d958.API.Shared.Resources.Errors;

namespace pc27414u20241d958.API.Services.Interfaces.Rest.Transform;

/// <summary>Assembler that translates ServicesError results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ServicesActionResultAssembler
{
    private static int ToStatusCodeFromServicesError(ServicesError error) => error switch
    {
        ServicesError.RentalOrderNotFound => StatusCodes.Status404NotFound,
        ServicesError.DuplicateCustomerAndVehicle => StatusCodes.Status409Conflict,
        ServicesError.InvalidAmount => StatusCodes.Status400BadRequest,
        ServicesError.InvalidRequestedAt => StatusCodes.Status400BadRequest,
        ServicesError.DuplicatePlateForDifferentVehicle => StatusCodes.Status409Conflict,
        ServicesError.OperationCancelled => StatusCodes.Status409Conflict,
        ServicesError.DatabaseError => StatusCodes.Status500InternalServerError,
        ServicesError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a create rental order result to an IActionResult.</summary>
    /// <param name="controller">The controller instance.</param>
    /// <param name="result">The result from the command service.</param>
    /// <param name="errorLocalizer">Localizer for error messages.</param>
    /// <param name="problemDetailsFactory">Factory to build problem detail responses.</param>
    /// <param name="successAction">Function to execute on success.</param>
    /// <returns>The appropriate IActionResult.</returns>
    public static IActionResult ToActionResultFromCreateRentalOrderResult(
        ControllerBase controller,
        Result<RentalOrder> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<RentalOrder, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCodeFromServicesError((ServicesError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
