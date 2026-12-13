using ClinicRegistry.Models;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Data;

// Ініціалізатор: викликається під час запуску застосунку
public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        // Створюємо базу / застосовуємо міграції, якщо їх ще не застосовано
        db.Database.Migrate();

        // Якщо лікарів немає взагалі - додаємо одного (на випадок порожньої бази)
        if (!db.Doctors.Any())
        {
            db.Doctors.Add(new Doctor { FullName = "Черговий лікар", Specialty = "терапевт", Cabinet = 100 });
            db.SaveChanges();
        }

        // Для перевірки пошуку і сторінок потрібно хоча б 15 пацієнтів.
        // Додаємо демо-пацієнтів, яких ще немає (перевіряємо за номером картки)
        var demo = new List<Patient>
        {
            new() { FullName = "Мороз Олена Петрівна",      BirthDate = new DateTime(1970, 6, 15),  Phone = "+380971234567", CardNumber = "10000011", DoctorId = 3 },
            new() { FullName = "Павленко Віктор Сергійович", BirthDate = new DateTime(1944, 3, 2),   Phone = "+380502345678", CardNumber = "10000012", DoctorId = 2 },
            new() { FullName = "Руденко Світлана Олегівна", BirthDate = new DateTime(1993, 10, 11), Phone = "+380633456789", CardNumber = "10000013", DoctorId = 1 },
            new() { FullName = "Ковальчук Микола Іванович", BirthDate = new DateTime(1967, 7, 27),  Phone = "+380684567890", CardNumber = "10000014", DoctorId = 2 },
            new() { FullName = "Іваненко Софія Андріївна",  BirthDate = new DateTime(2006, 2, 8),   Phone = "+380955678901", CardNumber = "10000015", DoctorId = 3 },
            new() { FullName = "Коваль Дмитро Петрович",    BirthDate = new DateTime(1981, 12, 1),  Phone = "+380736789012", CardNumber = "10000016", DoctorId = 1 },
        };

        var firstDoctorId = db.Doctors.Min(d => d.Id);
        foreach (var p in demo)
        {
            if (db.Patients.Any(x => x.CardNumber == p.CardNumber)) continue;
            if (!db.Doctors.Any(d => d.Id == p.DoctorId)) p.DoctorId = firstDoctorId;
            db.Patients.Add(p);
        }
        db.SaveChanges();
    }
}
