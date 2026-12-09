using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Patients;

public class DetailsModel : PageModel
{
    public Patient Patient { get; private set; } = default!;

    // id береться з адреси /Patients/Details/5
    public IActionResult OnGet(int id)
    {
        var p = PatientStore.Find(id);
        if (p == null) return NotFound();   // такого пацієнта немає - 404
        Patient = p;
        return Page();
    }

    // Кнопка "В архів"
    public IActionResult OnPostArchive(int id)
    {
        var p = PatientStore.Find(id);
        if (p == null) return NotFound();
        p.IsArchived = true;
        TempData["Message"] = $"Картку {p.CardNumber} перенесено в архів.";
        return RedirectToPage(new { id });   // повертаємось на цю ж сторінку
    }
}
