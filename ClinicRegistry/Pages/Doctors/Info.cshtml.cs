using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Doctors;

public class InfoModel : PageModel
{
    private readonly AppDbContext _db;
    public InfoModel(AppDbContext db) => _db = db;

    // Спеціальність лікаря з адреси (може бути порожньою)
    public string? Specialty { get; private set; }

    // Лікарі цієї спеціальності
    public List<Doctor> Doctors { get; private set; } = new();

    // Параметр specialty береться з маршруту: /Doctors/Info/{specialty}
    public async Task OnGetAsync(string? specialty)
    {
        if (!string.IsNullOrWhiteSpace(specialty))
        {
            Specialty = specialty;
            Doctors = await _db.Doctors.Where(d => d.Specialty == specialty).ToListAsync();
        }
    }
}
