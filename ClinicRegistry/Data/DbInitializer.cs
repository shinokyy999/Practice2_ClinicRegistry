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

        // Якщо дані вже є (наприклад, з HasData) - нічого не робимо
        if (db.Doctors.Any()) return;

        var doctor = new Doctor { FullName = "Черговий лікар", Specialty = "терапевт", Cabinet = 100 };
        db.Doctors.Add(doctor);
        db.Patients.Add(new Patient
        {
            FullName = "Тестовий Пацієнт Один",
            BirthDate = new DateTime(1980, 1, 1),
            Phone = "+380500000000",
            CardNumber = "99999999",
            Doctor = doctor
        });
        db.SaveChanges();
    }
}
