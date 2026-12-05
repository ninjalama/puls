using Microsoft.EntityFrameworkCore;

using Puls.Api.Contracts;
using Puls.Data;
using Puls.Data.Entities;

namespace Puls.Api.Services;

public interface IPulsService
{
    Task<List<ConditionResponse>> GetAllConditionsAsync();
    Task<PatientResponse> CreatePatientAsync(CreatePatientRequest request);
    Task<PatientResponse?> GetPatientByIdAsync(Guid patientId);
    Task<PatientResponse?> UpdatePatientConditionsAsync(Guid patientId, List<Guid> conditionIds);
    Task<bool> DeletePatientByIdAsync(Guid patientId);
    Task<List<PatientResponse>> GetAllPatientsAsync();
    Task<bool> AddConditionToPatientAsync(Guid patientId, Guid conditionId);
    Task<bool> RemoveConditionFromPatientAsync(Guid patientId, Guid conditionId);
}

public class PulsService(PulsDbContext db) : IPulsService
{

    public async Task<PatientResponse?> UpdatePatientConditionsAsync(Guid patientId, List<Guid> conditionIds)
    {
        var patient = await db.Patients
                        .Include(p => p.Conditions)
                        .FirstOrDefaultAsync(p => p.Id == patientId);

        if (patient is null)
        {
            return null;
        }

        var conditions = await db.Conditions
            .Where(c => conditionIds.Contains(c.Id))
            .ToListAsync();

        patient.Conditions.Clear();
        patient.Conditions.AddRange(conditions);

        await db.SaveChangesAsync();

        return new PatientResponse(
            patient.Id,
            patient.Name,
            patient.DateOfBirth,
            patient.GetAge(DateOnly.FromDateTime(DateTime.Now)),
            patient.Conditions.Select(c => new ConditionResponse(c.Id, c.Name)).ToList()
        );
    }

    public async Task<List<ConditionResponse>> GetAllConditionsAsync()
    {
        return await db.Conditions.Select(c => new ConditionResponse(c.Id, c.Name)).ToListAsync();
    }

    public async Task<PatientResponse?> GetPatientByIdAsync(Guid patientId)
    {
        return await db.Patients
                        .Where(p => p.Id == patientId)
                        .Include(p => p.Conditions)
                        .Select(
                            p => new PatientResponse(
                                p.Id,
                                p.Name,
                                p.DateOfBirth,
                                p.GetAge(DateOnly.FromDateTime(DateTime.Now)),
                                p.Conditions.Select(c => new ConditionResponse(c.Id, c.Name)).ToList()
                            )).FirstOrDefaultAsync();

    }

    public async Task<bool> DeletePatientByIdAsync(Guid patientId)
    {
        int deletedRows = await db.Patients
                            .Where(p => p.Id == patientId)
                            .ExecuteDeleteAsync();

        return deletedRows > 0;
    }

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
            newPatient.GetAge(DateOnly.FromDateTime(DateTime.Now)),
            newPatient.Conditions.Select(
                c => new ConditionResponse(
                    c.Id,
                    c.Name
                )
            ).ToList()
        );
    }

    public async Task<List<PatientResponse>> GetAllPatientsAsync()
    {
        return await db.Patients
            .Select(p => new PatientResponse(
                p.Id,
                p.Name,
                p.DateOfBirth,
                p.GetAge(DateOnly.FromDateTime(DateTime.Now)),
                p.Conditions
                    .Select(c => new ConditionResponse(c.Id, c.Name))
                    .ToList()))
            .ToListAsync();
    }

    public async Task<bool> AddConditionToPatientAsync(Guid patientId, Guid conditionId)
    {
        var patient = await db.Patients
                            .Include(p => p.Conditions)
                            .FirstOrDefaultAsync(p => p.Id == patientId);

        if (patient is null)
        {
            return false;
        }

        if (patient.Conditions.Any(c => c.Id == conditionId))
        {
            return true;
        }

        var condition = await db.Conditions.FindAsync(conditionId);

        if (condition is null)
        {
            return false;
        }

        patient.Conditions.Add(condition);
        await db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RemoveConditionFromPatientAsync(Guid patientId, Guid conditionId)
    {
        var patient = await db.Patients
                            .Include(p => p.Conditions)
                            .FirstOrDefaultAsync(p => p.Id == patientId);

        if (patient is null)
        {
            return false;
        }

        var condition = patient.Conditions.FirstOrDefault(c => c.Id == conditionId);

        if (condition is null)
        {
            return true;
        }

        patient.Conditions.Remove(condition);
        await db.SaveChangesAsync();

        return true;
    }
}
