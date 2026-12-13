using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Patients;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;
    public DeleteModel(AppDbContext context) => _context = context;

    public Patient Patient { get; set; } = default!;

    // GET: показуємо, що саме буде видалено
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _context.Patients.Include(p => p.Doctor)
                                             .AsNoTracking()
                                             .FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();
        Patient = patient;
        return Page();
    }

    // POST: видаляємо (тільки методом POST, не GET)
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient != null)
        {
            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Пацієнта {patient.FullName} видалено.";
        }
        return RedirectToPage("./Index");
    }
}
