using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Patients;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;
    public EditModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Patient Patient { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null) return NotFound();
        Patient = patient;
        await LoadDoctorsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        // 1) Беремо запис з бази (а не довіряємо всім полям форми)
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null) return NotFound();

        // 2) Початкове значення маркера - з прихованого поля форми
        _context.Entry(patient).Property(p => p.RowVersion).OriginalValue = Patient.RowVersion;

        // 3) Номер картки унікальний (крім самого цього пацієнта)
        if (await _context.Patients.AnyAsync(p => p.CardNumber == Patient.CardNumber && p.Id != id))
            ModelState.AddModelError("Patient.CardNumber", "Пацієнт з таким номером картки вже існує.");

        // 4) Копіюємо з форми ТІЛЬКИ дозволені поля (захист від overposting).
        //    Поля IsArchived, CreatedAt з форми змінити не можна.
        bool ok = await TryUpdateModelAsync(patient, "Patient",
            p => p.FullName, p => p.BirthDate, p => p.Phone, p => p.CardNumber, p => p.DoctorId);

        if (!ok || !ModelState.IsValid)
        {
            await LoadDoctorsAsync();
            return Page();
        }

        try
        {
            await _context.SaveChangesAsync();
            TempData["Message"] = "Зміни збережено.";
            return RedirectToPage("./Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            // Хтось інший уже змінив цей запис - жоден рядок не оновився
            ModelState.AddModelError(string.Empty,
                "Цей запис щойно змінив інший користувач. Перезавантажте сторінку і внесіть зміни ще раз.");
            await LoadDoctorsAsync();
            return Page();
        }
    }

    private async Task LoadDoctorsAsync()
    {
        var doctors = await _context.Doctors.OrderBy(d => d.FullName).ToListAsync();
        ViewData["Doctors"] = new SelectList(doctors, "Id", "FullTitle");
    }
}
