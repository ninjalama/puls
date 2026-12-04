using Puls.Data.Entities;

namespace Puls.Data.Seeding;

public static class PulsSeedData
{

    public static readonly List<Condition> Conditions =
        [
            new Condition {
                Id = Guid.Parse("58b49fd4-a6eb-4292-a7e1-c37c876589f3"),
                Name = "Diabetes"
            },
            new Condition {
                Id = Guid.Parse("ec9c1593-c34f-42f5-a488-e9070d1bd133"),
                Name = "Hypertensjon"
            },
        ];

    public static readonly List<Patient> Patients =
        [
            new Patient {
                Id = Guid.Parse("f371b07c-5a94-4a8a-865f-3b3ea3d9b2ea"),
                Name = "Test Testsersen",
                DateOfBirth = new DateOnly(1980, 10, 15),
                Conditions = [Conditions[0]]
            },
            new Patient {
                Id = Guid.Parse("f8e7c347-4c65-4e20-876b-1bf2f73b1165"),
                Name = "Test Testersen2",
                DateOfBirth = new DateOnly(1995, 3, 8),
                Conditions = [..Conditions]
            }
        ];
}
