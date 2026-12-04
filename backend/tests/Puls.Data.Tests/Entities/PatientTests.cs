using Puls.Data.Entities;

namespace Puls.Data.Tests.Entities;

public class PatientTests
{
    [Fact]
    public void GetAge_BirthdateInFuture_ThrowsArgumentException()
    {
        var today = new DateOnly(2020, 10, 20);

        var patient = new Patient
        {
            Name = "Firstname Lastname",
            DateOfBirth = new DateOnly(2020, 10, 21)
        };

        var exception = Assert.Throws<ArgumentException>(
            () => patient.GetAge(today)
        );

        Assert.Equal("Pasientens fødselsdag kan ikke være i framtiden", exception.Message);

    }

    [Theory]
    [InlineData("2019-10-11", "2020-10-10", 0)]
    [InlineData("2019-10-10", "2020-10-10", 1)]
    [InlineData("2010-05-05", "2020-10-10", 10)]
    public void GetAge_ValidDates_ReturnsCorrectAge(string birthDateText, string todayDateText, int expectedAge)
    {
        var birthdate = DateOnly.Parse(birthDateText);
        var today = DateOnly.Parse(todayDateText);

        var patient = new Patient
        {
            Name = "Firstname Lastname",
            DateOfBirth = birthdate
        };

        Assert.Equal(expectedAge, patient.GetAge(today));
    }
}
