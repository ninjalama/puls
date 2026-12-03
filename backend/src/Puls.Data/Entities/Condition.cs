namespace Puls.Data.Entities;

public class Condition
{
    public Guid Id { get; set; }
    public required string Name { get; set; }

    public List<Patient> Patients { get; set; } = [];
}
