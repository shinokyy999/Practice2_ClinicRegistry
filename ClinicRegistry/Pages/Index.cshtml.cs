using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace ClinicRegistry.Pages;

public class IndexModel : PageModel
{
    private readonly IDoctorService _doctors;
    public ClinicOptions Options { get; }

    public IndexModel(IDoctorService doctors, IOptions<ClinicOptions> options)
    {
        _doctors = doctors;
        Options = options.Value;
    }

    // Цифри для головної сторінки
    public int DoctorCount { get; set; }
    public List<string> Specialties { get; set; } = new();

    public async Task OnGetAsync()
    {
        var all = await _doctors.GetListAsync();
        DoctorCount = all.Count;
        Specialties = all.Select(d => d.Specialty).Distinct().OrderBy(s => s).ToList();
    }
}
