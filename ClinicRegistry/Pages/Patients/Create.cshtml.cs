using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Patients;

public class CreateModel : PageModel
{
    // Дані з форми автоматично потрапляють у цю властивість
    [BindProperty]
    public Patient Patient { get; set; } = new() { BirthDate = new DateTime(1990, 1, 1) };

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // Перевірка з варіанта: дата народження не може бути в майбутньому
        if (Patient.BirthDate > DateTime.Today)
        {
            ModelState.AddModelError("Patient.BirthDate", "Дата народження не може бути в майбутньому.");
            return Page();   // показуємо форму ще раз з помилкою
        }

        PatientStore.Add(Patient);
        TempData["Message"] = $"Пацієнта {Patient.FullName} додано.";
        return RedirectToPage("Index");   // Post-Redirect-Get
    }
}
