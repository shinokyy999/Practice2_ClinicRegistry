using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicRegistry.Pages.Patients;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    public CreateModel(AppDbContext db) => _db = db;

    // Дані з форми автоматично потрапляють у цю властивість
    [BindProperty]
    public Patient Patient { get; set; } = new() { BirthDate = new DateTime(1990, 1, 1) };

    public void OnGet()
    {
        LoadDoctors();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // 1) Перевірка атрибутів ([Required], [StringLength], [RegularExpression], [NotInFuture])
        if (!ModelState.IsValid)
        {
            LoadDoctors();
            return Page();
        }

        // 2) Номер картки має бути унікальним
        if (_db.Patients.Any(p => p.CardNumber == Patient.CardNumber))
            ModelState.AddModelError("Patient.CardNumber", "Пацієнт з таким номером картки вже існує.");

        // 3) Загальна перевірка для всієї форми: людина не може бути старшою за 120 років
        if (Patient.BirthDate < DateTime.Today.AddYears(-120))
            ModelState.AddModelError(string.Empty, "Перевірте дату народження: вік більше 120 років.");

        if (!ModelState.IsValid)
        {
            LoadDoctors();
            return Page();
        }

        _db.Patients.Add(Patient);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Пацієнта {Patient.FullName} додано.";
        return RedirectToPage("Index");   // Post-Redirect-Get
    }

    // Список лікарів для випадного списку (value = Id, текст = ПІБ)
    private void LoadDoctors()
    {
        ViewData["Doctors"] = new SelectList(_db.Doctors.OrderBy(d => d.FullName).ToList(), "Id", "FullName");
    }
}
