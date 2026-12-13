using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Doctors;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;
    public DeleteModel(AppDbContext context) => _context = context;

    public Doctor Doctor { get; set; } = default!;
    public int PatientCount { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var doctor = await _context.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        if (doctor == null) return NotFound();
        Doctor = doctor;
        PatientCount = await _context.Patients.CountAsync(p => p.DoctorId == id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor == null) return RedirectToPage("./Index");

        // Не можна видалити лікаря, у якого є пацієнти.
        // Перевіряємо самі, щоб показати зрозуміле повідомлення замість помилки бази
        if (await _context.Patients.AnyAsync(p => p.DoctorId == id))
        {
            ModelState.AddModelError(string.Empty,
                "Неможливо видалити лікаря, до якого записані пацієнти. Спочатку передайте пацієнтів іншому лікарю.");
            Doctor = doctor;
            PatientCount = await _context.Patients.CountAsync(p => p.DoctorId == id);
            return Page();
        }

        _context.Doctors.Remove(doctor);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Лікаря {doctor.FullName} видалено.";
        return RedirectToPage("./Index");
    }
}
