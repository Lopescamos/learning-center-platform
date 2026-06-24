namespace pc27426u20241d958.API.Agency.Domain.Model;

/// <summary>Error codes for the Agency bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public enum AgencyError
{
    None,
    AgentNotFound,
    DuplicateAgentContact,
    InvalidEmailAddress,
    InvalidPhoneNumber,
    PhoneLimitExceeded,
    ActiveAgentLimitExceeded,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
