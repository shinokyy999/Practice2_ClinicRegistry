using ClinicRegistry.Models;

namespace ClinicRegistry.Services;

// Що вміє сервіс лікарів
public interface IDoctorService
{
    Task<List<Doctor>> GetAllAsync();                        // для випадаючих списків
    Task<List<DoctorRow>> GetListAsync();                    // для таблиці (з кількістю пацієнтів)
    Task<List<Doctor>> GetBySpecialtyAsync(string specialty);
    Task<Doctor?> GetWithPatientsAsync(int id);
    Task<Doctor?> FindAsync(int id);
    Task<int> CountPatientsAsync(int doctorId);

    Task AddAsync(Doctor doctor);
    Task SaveAsync();
    Task<bool> DeleteAsync(int id);   // false - у лікаря є пацієнти, видаляти не можна
}

// Рядок таблиці лікарів
public record DoctorRow(int Id, string FullName, string Specialty, int Cabinet, int PatientCount)
{
    public string Initials => Doctor.MakeInitials(FullName);
}
