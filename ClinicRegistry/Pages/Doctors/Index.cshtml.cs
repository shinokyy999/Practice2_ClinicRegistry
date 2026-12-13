using ClinicRegistry.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Doctors;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    public IndexModel(AppDbContext context) => _context = context;

    // Один рядок таблиці: лікар + кількість його пацієнтів
    public record DoctorRow(int Id, string FullName, string Specialty, int Cabinet, int PatientCount);
    public List<DoctorRow> Doctors { get; set; } = new();

    public async Task OnGetAsync()
    {
        Doctors = await _context.Doctors
            .OrderBy(d => d.FullName)
            .Select(d => new DoctorRow(d.Id, d.FullName, d.Specialty, d.Cabinet, d.Patients.Count))
            .ToListAsync();
    }
}
