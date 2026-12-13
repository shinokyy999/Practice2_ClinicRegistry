using ClinicRegistry.Models;

namespace ClinicRegistry.Services;

// Запис на прийом до лікаря
public interface IAppointmentService
{
    Task<List<Appointment>> GetForUserAsync(string userId);   // записи одного користувача
    Task<List<Appointment>> GetAllAsync();                    // усі записи (для адміністратора)

    // Створити запис. Повертає текст помилки або null, якщо все добре
    Task<string?> CreateAsync(Appointment appointment);

    // Скасувати запис. Користувач може скасувати лише свій запис, адміністратор - будь-який
    Task<bool> CancelAsync(int id, string userId, bool isAdmin);
}
