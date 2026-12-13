using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class InfoModel : PageModel
{
    private readonly IDoctorService _doctors;
    public InfoModel(IDoctorService doctors) => _doctors = doctors;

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
            Doctors = await _doctors.GetBySpecialtyAsync(specialty);
        }
    }
}
