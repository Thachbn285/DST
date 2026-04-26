using DoHospital.Domain.Entities;
using DoHospital.Domain.Interfaces;
using DoHospital.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoHospital.Infrastructure.Repositories;

public class EfPatientRepository : IPatientRepository
{
    private readonly DoHospitalDbContext _context;

    public EfPatientRepository(DoHospitalDbContext context)
    {
        _context = context;
    }

    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _context.Patients
            .Include(p => p.Appointments)
            .Include(p => p.MedicalRecords)
            .Include(p => p.Admissions)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Patient?> GetByPatientNumberAsync(string patientNumber)
    {
        return await _context.Patients
            .FirstOrDefaultAsync(p => p.PatientNumber == patientNumber);
    }

    public async Task<IReadOnlyList<Patient>> GetAllAsync()
    {
        return await _context.Patients.ToListAsync();
    }

    public async Task<IReadOnlyList<Patient>> SearchAsync(string searchTerm)
    {
        return await _context.Patients
            .Where(p => p.FirstName.Contains(searchTerm) || 
                        p.LastName.Contains(searchTerm) || 
                        p.PatientNumber.Contains(searchTerm))
            .ToListAsync();
    }

    public async Task<Patient> AddAsync(Patient patient)
    {
        await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task UpdateAsync(Patient patient)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient != null)
        {
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
        }
    }
}
