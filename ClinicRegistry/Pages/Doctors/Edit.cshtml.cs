using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class EditModel : PageModel
{
    private readonly IDoctorService _doctors;
    public EditModel(IDoctorService doctors) => _doctors = doctors;

    [BindProperty]
    public Doctor Doctor { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var doctor = await _doctors.FindAsync(id);
        if (doctor == null) return NotFound();
        Doctor = doctor;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var doctor = await _doctors.FindAsync(id);
        if (doctor == null) return NotFound();

        // Копіюємо з форми тільки ці три поля (захист від overposting)
        if (!await TryUpdateModelAsync(doctor, "Doctor",
                d => d.FullName, d => d.Specialty, d => d.Cabinet))
        {
            return Page();
        }

        await _doctors.SaveAsync();
        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("./Index");
    }
}
