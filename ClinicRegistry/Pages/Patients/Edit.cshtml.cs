using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicRegistry.Pages.Patients;

public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Patient Patient { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var p = await _db.Patients.FindAsync(id);
        if (p == null) return NotFound();
        Patient = p;
        LoadDoctors();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        // Номер картки унікальний (крім самого цього пацієнта)
        if (_db.Patients.Any(p => p.CardNumber == Patient.CardNumber && p.Id != id))
            ModelState.AddModelError("Patient.CardNumber", "Пацієнт з таким номером картки вже існує.");

        if (!ModelState.IsValid)
        {
            LoadDoctors();
            return Page();
        }

        var old = await _db.Patients.FindAsync(id);
        if (old == null) return NotFound();

        // Переписуємо поля старого запису новими значеннями
        old.FullName = Patient.FullName;
        old.DoctorId = Patient.DoctorId;
        old.BirthDate = Patient.BirthDate;
        old.Phone = Patient.Phone;
        old.CardNumber = Patient.CardNumber;
        await _db.SaveChangesAsync();

        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("Details", new { id });
    }

    private void LoadDoctors()
    {
        ViewData["Doctors"] = new SelectList(_db.Doctors.OrderBy(d => d.FullName).ToList(), "Id", "FullName");
    }
}
