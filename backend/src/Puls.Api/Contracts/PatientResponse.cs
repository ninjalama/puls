namespace Puls.Api.Contracts;

public record PatientResponse(
    Guid Id,
    string Name,
    DateOnly DateOfBirth,
    List<ConditionResponse> Conditions
);
