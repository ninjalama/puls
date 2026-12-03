namespace Puls.Data.Entities;

public class Patient
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public DateOnly DateOfBirth { get; set; }

    public List<Condition> Conditions { get; set; } = [];
}
