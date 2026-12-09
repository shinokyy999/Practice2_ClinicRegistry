using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Patients;

public class EditModel : PageModel
{
    [BindProperty]
    public Patient Patient { get; set; } = default!;

    public IActionResult OnGet(int id)
    {
        var p = PatientStore.Find(id);
        if (p == null) return NotFound();
        Patient = p;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (!ModelState.IsValid) return Page();

        // Номер картки унікальний (крім самого цього пацієнта)
        if (PatientStore.GetAll().Any(p => p.CardNumber == Patient.CardNumber && p.Id != id))
        {
            ModelState.AddModelError("Patient.CardNumber", "Пацієнт з таким номером картки вже існує.");
            return Page();
        }

        var old = PatientStore.Find(id);
        if (old == null) return NotFound();

        // Переписуємо поля старого запису новими значеннями
        old.FullName = Patient.FullName;
        old.DoctorName = Patient.DoctorName;
        old.BirthDate = Patient.BirthDate;
        old.Phone = Patient.Phone;
        old.CardNumber = Patient.CardNumber;

        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("Details", new { id });
    }
}
