using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly IPatientService _patients;
    public IndexModel(IPatientService patients) => _patients = patients;

    // Рядки звіту: лікар, скільки в нього пацієнтів, середній вік, скільки 60+
    public List<DoctorStat> Stats { get; set; } = new();

    public async Task OnGetAsync()
    {
        Stats = await _patients.GetStatsAsync();   // запит з GroupBy - у сервісі
    }
}
