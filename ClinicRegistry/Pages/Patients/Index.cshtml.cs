using System.Text;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Patients;

public class IndexModel : PageModel
{
    public List<Patient> Patients { get; private set; } = new();
    public double AverageAge { get; private set; }

    // Текст пошуку з адреси (?Search=...). SupportsGet = true - щоб працювало для GET
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public void OnGet()
    {
        Patients = PatientStore.GetAll();

        // Пошук за ПІБ
        if (!string.IsNullOrWhiteSpace(Search))
            Patients = Patients.Where(p => p.FullName.Contains(Search, StringComparison.OrdinalIgnoreCase)).ToList();

        if (Patients.Count > 0)
            AverageAge = Patients.Average(p => p.Age);
    }

    // Видалення: форма з asp-page-handler="Delete"
    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = PatientStore.Remove(id) ? "Запис видалено." : "Запис не знайдено.";
        return RedirectToPage();
    }

    // Експорт у CSV: /Patients?handler=Export
    public IActionResult OnGetExport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;ПІБ;Лікар;Дата народження;Телефон;Номер картки");
        foreach (var p in PatientStore.GetAll())
            sb.AppendLine($"{p.Id};{p.FullName};{p.DoctorName};{p.BirthDate:dd.MM.yyyy};{p.Phone};{p.CardNumber}");

        // UTF-8 з BOM, щоб Excel правильно показав українські літери
        byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "patients.csv");
    }
}
