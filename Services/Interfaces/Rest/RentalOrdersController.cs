using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using pc27414u20241d958.API.Services.Application.CommandServices;
using pc27414u20241d958.API.Services.Interfaces.Rest.Resources;
using pc27414u20241d958.API.Services.Interfaces.Rest.Transform;
using pc27414u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using pc27414u20241d958.API.Shared.Resources.Errors;
using Swashbuckle.AspNetCore.Annotations;

namespace pc27414u20241d958.API.Services.Interfaces.Rest;

/// <summary>REST controller for rental order operations.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/rental-orders")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Rental Orders Endpoints.")]
public class RentalOrdersController(
    IRentalOrderCommandService rentalOrderCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Creates a new rental order.</summary>
    /// <param name="resource">The rental order data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>201 with the created rental order, or an error response.</returns>
    [HttpPost]
    [SwaggerOperation("Create Rental Order", "Create a new rental order.", OperationId = "CreateRentalOrder")]
    [SwaggerResponse(201, "The rental order was created.", typeof(RentalOrderResource))]
    [SwaggerResponse(400, "Invalid request data.")]
    [SwaggerResponse(409, "Conflict with existing data.")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateRentalOrder(
        [FromBody] CreateRentalOrderResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateRentalOrderCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await rentalOrderCommandService.Handle(command, cancellationToken);

        return ServicesActionResultAssembler.ToActionResultFromCreateRentalOrderResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => Created(
                $"api/v1/rental-orders/{created.RentalOrderId}",
                RentalOrderResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }
}
