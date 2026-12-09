using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class InfoModel : PageModel
{
    // Спеціальність лікаря з адреси (може бути порожньою)
    public string? Specialty { get; private set; }

    // Параметр specialty береться з маршруту: /Doctors/Info/{specialty}
    public void OnGet(string? specialty)
    {
        if (!string.IsNullOrWhiteSpace(specialty))
            Specialty = specialty;
    }
}
