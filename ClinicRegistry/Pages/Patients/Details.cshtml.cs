using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Patients;

public class DetailsModel : PageModel
{
    private readonly IPatientService _patients;
    public DetailsModel(IPatientService patients) => _patients = patients;

    public Patient Patient { get; set; } = default!;

    // id береться з адреси /Patients/Details/5
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _patients.GetDetailsAsync(id);
        if (patient == null) return NotFound();   // такого пацієнта немає - 404
        Patient = patient;
        return Page();
    }

    // Кнопка "В архів" (іменований обробник з дня 4)
    public async Task<IActionResult> OnPostArchiveAsync(int id)
    {
        var patient = await _patients.ArchiveAsync(id);
        if (patient == null) return NotFound();
        TempData["Message"] = $"Картку {patient.CardNumber} перенесено в архів.";
        return RedirectToPage(new { id });   // повертаємось на цю ж сторінку
    }
}
