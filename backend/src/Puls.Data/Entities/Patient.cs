namespace Puls.Data.Entities;

public class Patient
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public DateOnly DateOfBirth { get; set; }

    public List<Condition> Conditions { get; set; } = [];

    public int GetAge(DateOnly today)
    {
        if (DateOfBirth > today)
        {
            throw new ArgumentException("Pasientens fødselsdag kan ikke være i framtiden");
        }

        var age = today.Year - DateOfBirth.Year;

        // Trekk fra et år hvis pasientens bursdag ikke har vært enda
        if (DateOfBirth > today.AddYears(-age)) age--;

        return age;
    }
}
