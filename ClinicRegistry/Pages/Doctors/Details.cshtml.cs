using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Doctors;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;
    public DetailsModel(AppDbContext context) => _context = context;

    public Doctor Doctor { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        // Include - разом з лікарем одразу завантажуємо список його пацієнтів
        var doctor = await _context.Doctors
            .Include(d => d.Patients.OrderBy(p => p.FullName))
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);
        if (doctor == null) return NotFound();
        Doctor = doctor;
        return Page();
    }
}
