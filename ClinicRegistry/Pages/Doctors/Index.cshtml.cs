using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Doctors;

public class IndexModel : PageModel
{
    private readonly IDoctorService _doctors;
    public IndexModel(IDoctorService doctors) => _doctors = doctors;

    // Картки лікарів: лікар + кількість його пацієнтів
    public List<DoctorRow> Doctors { get; set; } = new();

    // Усі спеціальності - для кнопок-фільтрів угорі сторінки
    public List<string> Specialties { get; set; } = new();

    // Обрана спеціальність з адреси: /Doctors?specialty=терапевт
    [BindProperty(SupportsGet = true)]
    public string? Specialty { get; set; }

    public async Task OnGetAsync()
    {
        var all = await _doctors.GetListAsync();
        Specialties = all.Select(d => d.Specialty).Distinct().OrderBy(s => s).ToList();

        // Якщо фільтр обрано - залишаємо тільки лікарів цієї спеціальності
        Doctors = string.IsNullOrEmpty(Specialty)
            ? all
            : all.Where(d => d.Specialty == Specialty).ToList();
    }
}
