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
        // 1) Перевірка атрибутів ([Required], [StringLength], [RegularExpression], [NotInFuture])
        if (!ModelState.IsValid) return Page();

        // 2) Номер картки має бути унікальним
        if (PatientStore.GetAll().Any(p => p.CardNumber == Patient.CardNumber))
            ModelState.AddModelError("Patient.CardNumber", "Пацієнт з таким номером картки вже існує.");

        // 3) Загальна перевірка для всієї форми: людина не може бути старшою за 120 років
        if (Patient.BirthDate < DateTime.Today.AddYears(-120))
            ModelState.AddModelError(string.Empty, "Перевірте дату народження: вік більше 120 років.");

        if (!ModelState.IsValid) return Page();

        PatientStore.Add(Patient);
        TempData["Message"] = $"Пацієнта {Patient.FullName} додано.";
        return RedirectToPage("Index");   // Post-Redirect-Get
    }
}
