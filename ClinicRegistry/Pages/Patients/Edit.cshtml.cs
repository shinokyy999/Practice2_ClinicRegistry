using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicRegistry.Pages.Patients;

public class EditModel : PageModel
{
    private readonly IPatientService _patients;
    private readonly IDoctorService _doctors;

    public EditModel(IPatientService patients, IDoctorService doctors)
    {
        _patients = patients;
        _doctors = doctors;
    }

    [BindProperty]
    public Patient Patient { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _patients.FindAsync(id);
        if (patient == null) return NotFound();
        Patient = patient;
        await LoadDoctorsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        // 1) Беремо запис з бази (а не довіряємо всім полям форми)
        var patient = await _patients.FindAsync(id);
        if (patient == null) return NotFound();

        // 2) Номер картки унікальний (крім самого цього пацієнта)
        if (await _patients.CardExistsAsync(Patient.CardNumber, id))
            ModelState.AddModelError("Patient.CardNumber", "Пацієнт з таким номером картки вже існує.");

        // 3) Копіюємо з форми ТІЛЬКИ дозволені поля (захист від overposting).
        //    Поля IsArchived, CreatedAt з форми змінити не можна.
        bool ok = await TryUpdateModelAsync(patient, "Patient",
            p => p.FullName, p => p.BirthDate, p => p.Phone, p => p.CardNumber, p => p.DoctorId);

        if (!ok || !ModelState.IsValid)
        {
            await LoadDoctorsAsync();
            return Page();
        }

        // 4) Зберігаємо. RowVersion з прихованого поля - щоб помітити чужі зміни
        if (!await _patients.UpdateAsync(patient, Patient.RowVersion))
        {
            ModelState.AddModelError(string.Empty,
                "Цей запис щойно змінив інший користувач. Перезавантажте сторінку і внесіть зміни ще раз.");
            await LoadDoctorsAsync();
            return Page();
        }

        TempData["Message"] = "Зміни збережено.";
        return RedirectToPage("./Index");
    }

    private async Task LoadDoctorsAsync()
    {
        ViewData["Doctors"] = new SelectList(await _doctors.GetAllAsync(), "Id", "FullTitle");
    }
}
