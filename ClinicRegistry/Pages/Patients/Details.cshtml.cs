using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Patients;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db) => _db = db;

    public Patient Patient { get; private set; } = default!;

    // id береться з адреси /Patients/Details/5
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var p = await _db.Patients.Include(x => x.Doctor).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return NotFound();   // такого пацієнта немає - 404
        Patient = p;
        return Page();
    }

    // Кнопка "В архів"
    public async Task<IActionResult> OnPostArchiveAsync(int id)
    {
        var p = await _db.Patients.FindAsync(id);
        if (p == null) return NotFound();
        p.IsArchived = true;
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Картку {p.CardNumber} перенесено в архів.";
        return RedirectToPage(new { id });   // повертаємось на цю ж сторінку
    }
}
