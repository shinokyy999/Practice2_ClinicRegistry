using System.Text;
using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Patients;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;   // контекст бази приходить через конструктор

    public List<Patient> Patients { get; private set; } = new();
    public double AverageAge { get; private set; }

    // Текст пошуку з адреси (?Search=...). SupportsGet = true - щоб працювало для GET
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        // Include - разом з пацієнтом завантажуємо його лікаря
        var query = _db.Patients.Include(p => p.Doctor).AsQueryable();

        // Пошук за ПІБ
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(p => p.FullName.Contains(Search));

        Patients = await query.OrderBy(p => p.FullName).ToListAsync();

        if (Patients.Count > 0)
            AverageAge = Patients.Average(p => p.Age);
    }

    // Видалення: форма з asp-page-handler="Delete"
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var p = await _db.Patients.FindAsync(id);
        if (p == null)
        {
            TempData["Message"] = "Запис не знайдено.";
        }
        else
        {
            _db.Patients.Remove(p);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Запис видалено.";
        }
        return RedirectToPage();
    }

    // Експорт у CSV: /Patients?handler=Export
    public async Task<IActionResult> OnGetExportAsync()
    {
        var list = await _db.Patients.Include(p => p.Doctor).OrderBy(p => p.FullName).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Id;ПІБ;Лікар;Дата народження;Телефон;Номер картки");
        foreach (var p in list)
            sb.AppendLine($"{p.Id};{p.FullName};{p.Doctor?.FullName};{p.BirthDate:dd.MM.yyyy};{p.Phone};{p.CardNumber}");

        // UTF-8 з BOM, щоб Excel правильно показав українські літери
        byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "patients.csv");
    }
}
