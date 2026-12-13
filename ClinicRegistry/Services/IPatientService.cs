using ClinicRegistry.Models;

namespace ClinicRegistry.Services;

// Що вміє сервіс пацієнтів. Сторінки знають тільки цей інтерфейс, а не базу даних
public interface IPatientService
{
    // Одна сторінка списку з пошуком, фільтрами і сортуванням + текст SQL-запиту
    Task<(PaginatedList<Patient> Page, string Sql)> GetPageAsync(PatientFilter filter);

    Task<List<Patient>> GetAllAsync();                    // для експорту CSV
    Task<Patient?> GetDetailsAsync(int id);               // разом з лікарем, лише читання
    Task<Patient?> FindAsync(int id);                     // для редагування
    Task<bool> CardExistsAsync(string cardNumber, int exceptId = 0);

    Task AddAsync(Patient patient);
    Task<bool> UpdateAsync(Patient patient, byte[]? rowVersion);   // false - конфлікт паралельних змін
    Task<Patient?> DeleteAsync(int id);
    Task<Patient?> ArchiveAsync(int id);

    Task<List<DoctorStat>> GetStatsAsync();               // статистика за лікарями
}

// Рядок статистики: лікар, кількість пацієнтів, середній вік, скільки 60+
public record DoctorStat(string Doctor, string Specialty, int Count, double AvgAge, int Seniors);
