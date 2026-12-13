using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Patients;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;
    public DetailsModel(AppDbContext context) => _context = context;

    public Patient Patient { get; set; } = default!;

    // id береться з адреси /Patients/Details/5
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var patient = await _context.Patients.Include(p => p.Doctor)
                                             .AsNoTracking()
                                             .FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();   // такого пацієнта немає - 404
        Patient = patient;
        return Page();
    }

    // Кнопка "В архів" (іменований обробник з дня 4)
    public async Task<IActionResult> OnPostArchiveAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null) return NotFound();
        patient.IsArchived = true;
        await _context.SaveChangesAsync();
        TempData["Message"] = $"Картку {patient.CardNumber} перенесено в архів.";
        return RedirectToPage(new { id });   // повертаємось на цю ж сторінку
    }
}
