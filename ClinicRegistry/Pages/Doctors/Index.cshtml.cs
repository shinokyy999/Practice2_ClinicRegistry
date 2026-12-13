using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class IndexModel : PageModel
{
    private readonly IDoctorService _doctors;
    public IndexModel(IDoctorService doctors) => _doctors = doctors;

    // Рядки таблиці: лікар + кількість його пацієнтів
    public List<DoctorRow> Doctors { get; set; } = new();

    public async Task OnGetAsync()
    {
        Doctors = await _doctors.GetListAsync();
    }
}
