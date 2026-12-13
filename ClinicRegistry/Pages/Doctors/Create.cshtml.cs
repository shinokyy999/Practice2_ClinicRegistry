using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;
    public CreateModel(AppDbContext context) => _context = context;

    [BindProperty]
    public Doctor Doctor { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        _context.Doctors.Add(Doctor);
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Лікаря {Doctor.FullName} додано.";
        return RedirectToPage("./Index");
    }
}
