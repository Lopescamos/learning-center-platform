using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730pc2u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730pc2u20241d958.API.Shared.Resources.Errors;
using si730pc2u20241d958.API.Subscriptions.Application.CommandServices;
using si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Resources;
using si730pc2u20241d958.API.Subscriptions.Interfaces.Rest.Transform;
using Swashbuckle.AspNetCore.Annotations;

namespace si730pc2u20241d958.API.Subscriptions.Interfaces.Rest;

/// <summary>REST controller for Plans endpoints.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Plans Endpoints.")]
public class PlansController(
    IPlanCommandService planCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Creates a new Plan.</summary>
    [HttpPost]
    [SwaggerOperation("Create Plan", "Creates a new plan in travelers.io.", OperationId = "CreatePlan")]
    [SwaggerResponse(201, "The plan was created.", typeof(PlanResource))]
    [SwaggerResponse(400, "Invalid plan data.")]
    [SwaggerResponse(409, "Conflict: duplicate name or default plan already exists.")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreatePlan(
        [FromBody] CreatePlanResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreatePlanCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await planCommandService.Handle(command, cancellationToken);

        return SubscriptionsActionResultAssembler.ToActionResultFromCreatePlanResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdPlan => Created(
                $"api/v1/plans/{createdPlan.Id}",
                PlanResourceFromEntityAssembler.ToResourceFromEntity(createdPlan)));
    }
}
