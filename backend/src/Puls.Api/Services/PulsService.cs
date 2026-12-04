using Microsoft.EntityFrameworkCore;

using Puls.Api.Contracts;
using Puls.Data;
using Puls.Data.Entities;

namespace Puls.Api.Services;

public interface IPulsService
{
    Task<PatientResponse> CreatePatientAsync(CreatePatientRequest request);
}

public class PulsService(PulsDbContext db) : IPulsService
{
    public async Task<PatientResponse> CreatePatientAsync(CreatePatientRequest request)
    {
        var conditions = await db.Conditions
            .Where(c => request.ConditionIds.Contains(c.Id))
            .ToListAsync();

        var newPatient = new Patient
        {
            Name = request.Name,
            DateOfBirth = request.DateOfBirth,
            Conditions = conditions
        };

        db.Patients.Add(newPatient);
        await db.SaveChangesAsync();

        return new PatientResponse(
            newPatient.Id,
            newPatient.Name,
            newPatient.DateOfBirth,
            newPatient.Conditions.Select(
                c => new ConditionResponse(
                    c.Id,
                    c.Name
                )
            ).ToList()
        );
    }
}
