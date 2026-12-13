using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicRegistry.Pages.Patients;

public class CreateModel : PageModel
{
    private readonly IPatientService _patients;
    private readonly IDoctorService _doctors;

    public CreateModel(IPatientService patients, IDoctorService doctors)
    {
        _patients = patients;
        _doctors = doctors;
    }

    // Дані з форми автоматично потрапляють у цю властивість
    [BindProperty]
    public Patient Patient { get; set; } = new() { BirthDate = new DateTime(1990, 1, 1) };

    public async Task OnGetAsync()
    {
        await LoadDoctorsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Номер картки має бути унікальним
        if (await _patients.CardExistsAsync(Patient.CardNumber))
            ModelState.AddModelError("Patient.CardNumber", "Пацієнт з таким номером картки вже існує.");

        // Людина не може бути старшою за 120 років
        if (Patient.BirthDate < DateTime.Today.AddYears(-120))
            ModelState.AddModelError(string.Empty, "Перевірте дату народження: вік більше 120 років.");

        // Є помилки - показуємо форму ще раз з повідомленнями
        if (!ModelState.IsValid)
        {
            await LoadDoctorsAsync();
            return Page();
        }

        await _patients.AddAsync(Patient);
        TempData["Message"] = $"Пацієнта {Patient.FullName} додано.";
        return RedirectToPage("./Index");   // Post-Redirect-Get
    }

    // Список лікарів для випадаючого списку: value = Id, текст = "ПІБ (спеціальність)"
    private async Task LoadDoctorsAsync()
    {
        ViewData["Doctors"] = new SelectList(await _doctors.GetAllAsync(), "Id", "FullTitle");
    }
}
