using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class DeleteModel : PageModel
{
    private readonly IDoctorService _doctors;
    public DeleteModel(IDoctorService doctors) => _doctors = doctors;

    public Doctor Doctor { get; set; } = default!;
    public int PatientCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var doctor = await _doctors.FindAsync(id);
        if (doctor == null) return NotFound();
        Doctor = doctor;
        PatientCount = await _doctors.CountPatientsAsync(id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var doctor = await _doctors.FindAsync(id);
        if (doctor == null) return RedirectToPage("./Index");

        // Сервіс поверне false, якщо в лікаря є пацієнти
        if (!await _doctors.DeleteAsync(id))
        {
            ModelState.AddModelError(string.Empty,
                "Неможливо видалити лікаря, до якого записані пацієнти. Спочатку передайте пацієнтів іншому лікарю.");
            Doctor = doctor;
            PatientCount = await _doctors.CountPatientsAsync(id);
            return Page();
        }

        TempData["Message"] = $"Лікаря {doctor.FullName} видалено.";
        return RedirectToPage("./Index");
    }
}
