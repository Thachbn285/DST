using DoHospital.Domain.Entities;

namespace DoHospital.Domain.Interfaces;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(int id);
    Task<Patient?> GetByPatientNumberAsync(string patientNumber);
    Task<IReadOnlyList<Patient>> GetAllAsync();
    Task<IReadOnlyList<Patient>> SearchAsync(string searchTerm);
    Task<Patient> AddAsync(Patient patient);
    Task UpdateAsync(Patient patient);
    Task DeleteAsync(int id);
}
