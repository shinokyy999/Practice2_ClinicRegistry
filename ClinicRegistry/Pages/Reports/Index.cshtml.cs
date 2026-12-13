using ClinicRegistry.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    public IndexModel(AppDbContext context) => _context = context;

    // Один рядок звіту: лікар, скільки в нього пацієнтів, середній вік, скільки 60+
    public record DoctorStat(string Doctor, string Specialty, int Count, double AvgAge, int Seniors);

    public List<DoctorStat> Stats { get; set; } = new();

    public async Task OnGetAsync()
    {
        var today = DateTime.Today;
        var senior = today.AddYears(-60);   // народжені до цієї дати мають 60+

        // GroupBy: групуємо пацієнтів за лікарем і рахуємо підсумки в кожній групі.
        // EF Core перетворює це в SQL з GROUP BY, COUNT і AVG.
        // Вік тут рахується за роками (DATEDIFF), тому він приблизний (±1 рік)
        Stats = await _context.Patients
            .GroupBy(p => new { p.Doctor!.FullName, p.Doctor.Specialty })
            .OrderByDescending(g => g.Count())          // спочатку лікарі з більшою кількістю пацієнтів
            .Select(g => new DoctorStat(
                g.Key.FullName,
                g.Key.Specialty,
                g.Count(),
                g.Average(p => (double)EF.Functions.DateDiffYear(p.BirthDate, today)),
                g.Count(p => p.BirthDate <= senior)))
            .ToListAsync();
    }
}
