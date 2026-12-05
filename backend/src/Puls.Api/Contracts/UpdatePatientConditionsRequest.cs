namespace Puls.Api.Contracts;

public record UpdatePatientConditionsRequest(
    List<Guid> ConditionIds
);
