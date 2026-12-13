using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class CreateModel : PageModel
{
    private readonly IDoctorService _doctors;
    public CreateModel(IDoctorService doctors) => _doctors = doctors;

    [BindProperty]
    public Doctor Doctor { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        await _doctors.AddAsync(Doctor);
        TempData["Message"] = $"Лікаря {Doctor.FullName} додано.";
        return RedirectToPage("./Index");
    }
}
