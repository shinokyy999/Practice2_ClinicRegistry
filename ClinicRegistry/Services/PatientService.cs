using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Services;

// Уся робота з таблицею Patients зібрана тут
public class PatientService : IPatientService
{
    private readonly AppDbContext _context;
    private readonly ILogger<PatientService> _logger;

    // Контекст і журнал приходять через конструктор (впровадження залежностей, DI)
    public PatientService(AppDbContext context, ILogger<PatientService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(PaginatedList<Patient> Page, string Sql)> GetPageAsync(PatientFilter f)
    {
        IQueryable<Patient> query = _context.Patients.Include(p => p.Doctor).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(f.Search))
            query = query.Where(p => p.FullName.Contains(f.Search.Trim()));

        if (f.DoctorId.HasValue)
            query = query.Where(p => p.DoctorId == f.DoctorId);

        // Вік переводимо в дату народження
        var today = DateTime.Today;
        if (f.AgeFrom.HasValue)
            query = query.Where(p => p.BirthDate <= today.AddYears(-f.AgeFrom.Value));
        if (f.AgeTo.HasValue)
            query = query.Where(p => p.BirthDate > today.AddYears(-(f.AgeTo.Value + 1)));

        query = f.SortOrder switch
        {
            "name_desc"  => query.OrderByDescending(p => p.FullName),
            "birth"      => query.OrderBy(p => p.BirthDate),
            "birth_desc" => query.OrderByDescending(p => p.BirthDate),
            _            => query.OrderBy(p => p.FullName)
        };

        var page = await PaginatedList<Patient>.CreateAsync(query, f.PageIndex, f.PageSize);
        string sql = query.Skip((page.PageIndex - 1) * f.PageSize).Take(f.PageSize).ToQueryString();
        return (page, sql);
    }

    public Task<List<Patient>> GetAllAsync() =>
        _context.Patients.Include(p => p.Doctor).AsNoTracking().OrderBy(p => p.FullName).ToListAsync();

    public Task<Patient?> GetDetailsAsync(int id) =>
        _context.Patients.Include(p => p.Doctor).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Patient?> FindAsync(int id) => await _context.Patients.FindAsync(id);

    public Task<bool> CardExistsAsync(string cardNumber, int exceptId = 0) =>
        _context.Patients.AnyAsync(p => p.CardNumber == cardNumber && p.Id != exceptId);

    public async Task AddAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Додано пацієнта {Id} ({Card})", patient.Id, patient.CardNumber);
    }

    public async Task<bool> UpdateAsync(Patient patient, byte[]? rowVersion)
    {
        // Значення маркера, яке бачив користувач, коли відкривав форму
        _context.Entry(patient).Property(p => p.RowVersion).OriginalValue = rowVersion;
        try
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation("Змінено пацієнта {Id}", patient.Id);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Конфлікт паралельних змін для пацієнта {Id}", patient.Id);
            return false;
        }
    }

    public async Task<Patient?> DeleteAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null) return null;
        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Видалено пацієнта {Id} ({Name})", id, patient.FullName);
        return patient;
    }

    public async Task<Patient?> ArchiveAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null) return null;
        patient.IsArchived = true;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Картку {Card} перенесено в архів", patient.CardNumber);
        return patient;
    }

    public async Task<List<DoctorStat>> GetStatsAsync()
    {
        var today = DateTime.Today;
        var senior = today.AddYears(-60);   // народжені до цієї дати мають 60+

        // GroupBy -> SQL з GROUP BY, COUNT і AVG. Вік за роками (DATEDIFF), тобто приблизний
        return await _context.Patients
            .GroupBy(p => new { p.Doctor!.FullName, p.Doctor.Specialty })
            .OrderByDescending(g => g.Count())
            .Select(g => new DoctorStat(
                g.Key.FullName,
                g.Key.Specialty,
                g.Count(),
                g.Average(p => (double)EF.Functions.DateDiffYear(p.BirthDate, today)),
                g.Count(p => p.BirthDate <= senior)))
            .ToListAsync();
    }
}
