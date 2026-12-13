using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Services;

// Уся робота з таблицею Doctors
public class DoctorService : IDoctorService
{
    private readonly AppDbContext _context;
    private readonly ILogger<DoctorService> _logger;

    public DoctorService(AppDbContext context, ILogger<DoctorService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<List<Doctor>> GetAllAsync() =>
        _context.Doctors.AsNoTracking().OrderBy(d => d.FullName).ToListAsync();

    public Task<List<DoctorRow>> GetListAsync() =>
        _context.Doctors
            .OrderBy(d => d.FullName)
            .Select(d => new DoctorRow(d.Id, d.FullName, d.Specialty, d.Cabinet, d.Patients.Count))
            .ToListAsync();

    public Task<List<Doctor>> GetBySpecialtyAsync(string specialty) =>
        _context.Doctors.AsNoTracking().Where(d => d.Specialty == specialty).ToListAsync();

    public Task<Doctor?> GetWithPatientsAsync(int id) =>
        _context.Doctors
            .Include(d => d.Patients.OrderBy(p => p.FullName))   // жадібне завантаження пацієнтів
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task<Doctor?> FindAsync(int id) => await _context.Doctors.FindAsync(id);

    public Task<int> CountPatientsAsync(int doctorId) =>
        _context.Patients.CountAsync(p => p.DoctorId == doctorId);

    public async Task AddAsync(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Додано лікаря {Id} ({Name})", doctor.Id, doctor.FullName);
    }

    public Task SaveAsync() => _context.SaveChangesAsync();

    public async Task<bool> DeleteAsync(int id)
    {
        // Не видаляємо лікаря, у якого є пацієнти або записи на прийом (зрозуміле повідомлення замість помилки бази)
        if (await _context.Patients.AnyAsync(p => p.DoctorId == id) ||
            await _context.Appointments.AnyAsync(a => a.DoctorId == id))
        {
            _logger.LogWarning("Спроба видалити лікаря {Id}, у якого є пацієнти", id);
            return false;
        }
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor != null)
        {
            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Видалено лікаря {Id}", id);
        }
        return true;
    }
}
