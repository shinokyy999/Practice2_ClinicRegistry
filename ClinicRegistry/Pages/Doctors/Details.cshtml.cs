using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class DetailsModel : PageModel
{
    private readonly IDoctorService _doctors;
    public DetailsModel(IDoctorService doctors) => _doctors = doctors;

    public Doctor Doctor { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Лікар разом зі списком його пацієнтів (Include у сервісі)
        var doctor = await _doctors.GetWithPatientsAsync(id);
        if (doctor == null) return NotFound();
        Doctor = doctor;
        return Page();
    }
}
