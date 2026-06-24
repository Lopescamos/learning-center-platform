using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;
using si730pc2u20241d958.API.BoundedContext.Application.CommandServices;
using si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Resources;
using si730pc2u20241d958.API.BoundedContext.Interfaces.Rest.Transform;
using si730pc2u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730pc2u20241d958.API.Shared.Resources.Errors;

namespace si730pc2u20241d958.API.BoundedContext.Interfaces.Rest;

/// <summary>
/// REST controller exposing the Aggregates endpoint.
/// The route resolves to /api/v1/aggregates via [controller] + KebabCaseRouteNamingConvention.
/// If the exam requires a different URL (e.g. /api/v1/rental-orders), rename the controller class
/// or use [Route("api/v1/rental-orders")] explicitly.
/// </summary>
/// <remarks>Author Name</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Aggregate Endpoints.")]
public class AggregatesController(
    IAggregateCommandService aggregateCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>
    /// Creates a new Aggregate.
    /// All exams only require a POST operation — no GET, PUT, or DELETE.
    /// </summary>
    /// <param name="resource">The request body with the aggregate data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>HTTP 201 with the created aggregate resource, or an error response.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary        = "Create Aggregate",
        Description    = "Registers a new Aggregate. Applies all business-rule validations.",
        OperationId    = "CreateAggregate")]
    [SwaggerResponse(201, "The aggregate was created successfully.", typeof(AggregateResource))]
    [SwaggerResponse(400, "Invalid request data (bad enum value, invalid field, etc.).")]
    [SwaggerResponse(409, "Business rule violation (duplicate, flag conflict, or limit exceeded).")]
    [SwaggerResponse(500, "Unexpected internal server error.")]
    public async Task<IActionResult> CreateAggregate(
        [FromBody] CreateAggregateResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateAggregateCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result  = await aggregateCommandService.Handle(command, cancellationToken);

        return BoundedContextActionResultAssembler.ToActionResultFromCreateAggregateResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => Created(
                $"api/v1/aggregates/{created.Id}",
                AggregateResourceFromEntityAssembler.ToResourceFromEntity(created)));

        // If the exam requires a path parameter (e.g. heroId in /api/v1/heros/{heroId}):
        // Change [HttpPost] to [HttpPost("{heroId:long}")]
        // Add parameter: long heroId
        // Pass heroId to the assembler: ToCommandFromResource(heroId, resource)
    }
}
