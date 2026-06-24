using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;
using pc27426u20241d958.API.Agency.Application.CommandServices;
using pc27426u20241d958.API.Agency.Interfaces.Rest.Resources;
using pc27426u20241d958.API.Agency.Interfaces.Rest.Transform;
using pc27426u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using pc27426u20241d958.API.Shared.Resources.Errors;

namespace pc27426u20241d958.API.Agency.Interfaces.Rest;

/// <summary>REST controller exposing Agent endpoints for FinanSecure.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Agent Endpoints.")]
public class AgentsController(
    IAgentCommandService agentCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Creates a new Agent.</summary>
    [HttpPost]
    [SwaggerOperation("Create Agent", "Register a new agent in FinanSecure.", OperationId = "CreateAgent")]
    [SwaggerResponse(201, "The agent was created successfully.", typeof(AgentResource))]
    [SwaggerResponse(400, "Invalid request data (bad email, bad phone, etc.).")]
    [SwaggerResponse(409, "Business rule violation (duplicate contact, phone or agent limit).")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateAgent(
        [FromBody] CreateAgentResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateAgentCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await agentCommandService.Handle(command, cancellationToken);

        return AgencyActionResultAssembler.ToActionResultFromCreateAgentResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            createdAgent => StatusCode(201, AgentResourceFromEntityAssembler.ToResourceFromEntity(createdAgent)));
    }
}
