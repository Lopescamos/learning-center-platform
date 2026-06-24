using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using pc27426u20241d958.API.Agency.Application.CommandServices;
using pc27426u20241d958.API.Agency.Domain.Model;
using pc27426u20241d958.API.Agency.Domain.Model.Aggregates;
using pc27426u20241d958.API.Agency.Domain.Model.Commands;
using pc27426u20241d958.API.Agency.Domain.Model.ValueObjects;
using pc27426u20241d958.API.Agency.Domain.Repositories;
using pc27426u20241d958.API.Shared.Application.Model;
using pc27426u20241d958.API.Shared.Domain.Repositories;
using pc27426u20241d958.API.Shared.Resources.Errors;

namespace pc27426u20241d958.API.Agency.Application.Internal.CommandServices;

/// <summary>Handles agent command operations including business-rule validation.</summary>
/// <remarks>Kevin Lopez</remarks>
public class AgentCommandService(
    IAgentRepository agentRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer,
    IConfiguration configuration)
    : IAgentCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<Agent>> Handle(CreateAgentCommand command, CancellationToken cancellationToken)
    {
        // Validate email
        var email = new EmailAddress(command.ContactEmail);
        if (!email.IsValid())
            return Result<Agent>.Failure(AgencyError.InvalidEmailAddress,
                _localizer[nameof(AgencyError.InvalidEmailAddress)]);

        // Validate phone
        var phone = new PhoneNumber(command.ContactPhone);
        if (!phone.IsValid())
            return Result<Agent>.Failure(AgencyError.InvalidPhoneNumber,
                _localizer[nameof(AgencyError.InvalidPhoneNumber)]);

        // BR1: no duplicate contact (first+last) in same company+country
        if (await agentRepository.ExistsByNameAndCompanyAndCountryAsync(
                command.RepresentativeFirstName, command.RepresentativeLastName,
                command.CompanyName, command.CountryOrRegion, cancellationToken))
            return Result<Agent>.Failure(AgencyError.DuplicateAgentContact,
                _localizer[nameof(AgencyError.DuplicateAgentContact)]);

        // BR2: phone cannot be used by more than 3 distinct agents in same company
        var phoneCount = await agentRepository.CountByPhoneAndCompanyAsync(phone, command.CompanyName, cancellationToken);
        if (phoneCount >= 3)
            return Result<Agent>.Failure(AgencyError.PhoneLimitExceeded,
                _localizer[nameof(AgencyError.PhoneLimitExceeded)]);

        // BR3: configurable max active agents per company per country
        var maxAgents = configuration.GetValue<int>("AgencySettings:MaxAgentsPerCompanyPerCountry", 50);
        var activeCount = await agentRepository.CountByCompanyAndCountryAsync(
            command.CompanyName, command.CountryOrRegion, cancellationToken);
        if (activeCount >= maxAgents)
            return Result<Agent>.Failure(AgencyError.ActiveAgentLimitExceeded,
                _localizer[nameof(AgencyError.ActiveAgentLimitExceeded)]);

        var agent = new Agent(command);
        try
        {
            await agentRepository.AddAsync(agent, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Agent>.Success(agent);
        }
        catch (OperationCanceledException)
        {
            return Result<Agent>.Failure(AgencyError.OperationCancelled,
                _localizer[nameof(AgencyError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Agent>.Failure(AgencyError.DatabaseError,
                _localizer[nameof(AgencyError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Agent>.Failure(AgencyError.InternalServerError,
                _localizer[nameof(AgencyError.InternalServerError)]);
        }
    }
}
