namespace Puls.Api.Contracts;

public record PatientResponse(
    Guid Id,
    string Name,
    DateOnly DateOfBirth,
    int Age,
    List<ConditionResponse> Conditions
);
