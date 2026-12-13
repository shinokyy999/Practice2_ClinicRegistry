using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ClinicRegistry.Services;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _context;
    private readonly ClinicOptions _options;
    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(AppDbContext context, IOptions<ClinicOptions> options,
                              ILogger<AppointmentService> logger)
    {
        _context = context;
        _options = options.Value;   // години роботи і тривалість прийому - з appsettings.json
        _logger = logger;
    }

    public Task<List<Appointment>> GetForUserAsync(string userId) =>
        _context.Appointments.Include(a => a.Doctor).AsNoTracking()
            .Where(a => a.UserId == userId)
            .OrderBy(a => a.VisitTime)
            .ToListAsync();

    public Task<List<Appointment>> GetAllAsync() =>
        _context.Appointments.Include(a => a.Doctor).AsNoTracking()
            .OrderBy(a => a.VisitTime)
            .ToListAsync();

    public async Task<string?> CreateAsync(Appointment a)
    {
        var t = a.VisitTime;

        // 1) Не можна записатися на минулий час
        if (t <= DateTime.Now)
            return "Не можна записатися на дату або час у минулому.";

        // 2) Тільки робочі дні
        if (t.DayOfWeek == DayOfWeek.Saturday || t.DayOfWeek == DayOfWeek.Sunday)
            return "У суботу і неділю поліклініка не працює.";

        // 3) Тільки в робочі години і на початок "слоту" (наприклад, 09:00, 09:30)
        if (t.Hour < _options.WorkDayStart || t.Hour >= _options.WorkDayEnd)
            return $"Прийом триває з {_options.WorkDayStart}:00 до {_options.WorkDayEnd}:00.";
        if (t.Minute % _options.SlotMinutes != 0 || t.Second != 0)
            return $"Оберіть час, кратний {_options.SlotMinutes} хв (наприклад, 09:00 або 09:30).";

        // 4) Лікар існує?
        if (!await _context.Doctors.AnyAsync(d => d.Id == a.DoctorId))
            return "Такого лікаря немає.";

        // 5) Час у цього лікаря вже зайнятий?
        if (await _context.Appointments.AnyAsync(x => x.DoctorId == a.DoctorId && x.VisitTime == t))
            return "Цей час у лікаря вже зайнятий. Оберіть інший.";

        _context.Appointments.Add(a);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Новий запис {Id}: лікар {Doctor}, {Time}", a.Id, a.DoctorId, t);
        return null;
    }

    public async Task<bool> CancelAsync(int id, string userId, bool isAdmin)
    {
        var a = await _context.Appointments.FindAsync(id);
        // Чужий запис скасувати не можна (тільки адміністратору)
        if (a == null || (a.UserId != userId && !isAdmin))
            return false;

        _context.Appointments.Remove(a);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Запис {Id} скасовано", id);
        return true;
    }
}
