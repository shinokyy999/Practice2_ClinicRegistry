using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Patients;

public class DeleteModel : PageModel
{
    private readonly IPatientService _patients;
    public DeleteModel(IPatientService patients) => _patients = patients;

    public Patient Patient { get; set; } = default!;

    // GET: показуємо, що саме буде видалено
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _patients.GetDetailsAsync(id);
        if (patient == null) return NotFound();
        Patient = patient;
        return Page();
    }

    // POST: видаляємо (тільки методом POST, не GET)
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var patient = await _patients.DeleteAsync(id);
        if (patient != null)
            TempData["Message"] = $"Пацієнта {patient.FullName} видалено.";
        return RedirectToPage("./Index");
    }
}
