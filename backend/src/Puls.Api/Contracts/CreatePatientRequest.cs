namespace Puls.Api.Contracts;

public record CreatePatientRequest(
    string Name,
    DateOnly DateOfBirth,
    List<Guid> ConditionIds
);
