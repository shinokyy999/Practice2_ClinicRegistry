using System.Security.Claims;
using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Appointments;

// Мої записи на прийом (адміністратор бачить усі записи)
public class IndexModel : PageModel
{
    private readonly IAppointmentService _appointments;
    public IndexModel(IAppointmentService appointments) => _appointments = appointments;

    public List<Appointment> Appointments { get; set; } = new();
    public bool IsAdmin => User.IsInRole("Admin");

    // Id користувача, який увійшов (з cookie входу)
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task OnGetAsync()
    {
        Appointments = IsAdmin
            ? await _appointments.GetAllAsync()
            : await _appointments.GetForUserAsync(UserId);
    }

    // Кнопка "Скасувати" біля запису
    public async Task<IActionResult> OnPostCancelAsync(int id)
    {
        bool ok = await _appointments.CancelAsync(id, UserId, IsAdmin);
        if (ok) TempData["Message"] = "Запис скасовано.";
        else TempData["Error"] = "Скасувати можна лише власний запис.";
        return RedirectToPage();
    }
}
