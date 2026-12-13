using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Patients;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;
    public CreateModel(AppDbContext context) => _context = context;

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
        if (await _context.Patients.AnyAsync(p => p.CardNumber == Patient.CardNumber))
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

        _context.Patients.Add(Patient);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Пацієнта {Patient.FullName} додано.";
        return RedirectToPage("./Index");   // Post-Redirect-Get
    }

    // Список лікарів для випадаючого списку: value = Id, текст = "ПІБ (спеціальність)"
    private async Task LoadDoctorsAsync()
    {
        var doctors = await _context.Doctors.OrderBy(d => d.FullName).ToListAsync();
        ViewData["Doctors"] = new SelectList(doctors, "Id", "FullTitle");
    }
}
