using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClinicRegistry.Pages.Patients;

public class IndexModel : PageModel
{
    // Список пацієнтів, який виводимо на сторінці
    public List<Patient> Patients { get; private set; } = new();

    // Середній вік пацієнтів (рахуємо через LINQ)
    public double AverageAge { get; private set; }

    public void OnGet()
    {
        Patients = new List<Patient>
        {
            new() { Id = 1, FullName = "Коваленко Іван Петрович",   DoctorName = "Мельник О.В.", BirthDate = new DateTime(1958, 2, 14),  Phone = "+380501112233", CardNumber = "10000001" },
            new() { Id = 2, FullName = "Сидоренко Марія Олегівна",  DoctorName = "Бойко С.М.",   BirthDate = new DateTime(1990, 7, 3),   Phone = "+380672223344", CardNumber = "10000002" },
            new() { Id = 3, FullName = "Ткаченко Олег Іванович",    DoctorName = "Мельник О.В.", BirthDate = new DateTime(1975, 11, 21), Phone = "+380933334455", CardNumber = "10000003" },
            new() { Id = 4, FullName = "Литвин Анна Сергіївна",     DoctorName = "Кравець Н.І.", BirthDate = new DateTime(2001, 5, 9),   Phone = "+380664445566", CardNumber = "10000004" },
            new() { Id = 5, FullName = "Гончар Петро Миколайович",  DoctorName = "Бойко С.М.",   BirthDate = new DateTime(1949, 1, 30),  Phone = "+380505556677", CardNumber = "10000005" },
            new() { Id = 6, FullName = "Савчук Ірина Василівна",    DoctorName = "Кравець Н.І.", BirthDate = new DateTime(1985, 9, 17),  Phone = "+380976667788", CardNumber = "10000006" },
            new() { Id = 7, FullName = "Бондар Василь Андрійович",  DoctorName = "Мельник О.В.", BirthDate = new DateTime(1962, 4, 2),   Phone = "+380687778899", CardNumber = "10000007" },
            new() { Id = 8, FullName = "Остапенко Юлія Романівна",  DoctorName = "Бойко С.М.",   BirthDate = new DateTime(2004, 12, 25), Phone = "+380638889900", CardNumber = "10000008" },
        };

        if (Patients.Count > 0)
            AverageAge = Patients.Average(p => p.Age);
    }
}
