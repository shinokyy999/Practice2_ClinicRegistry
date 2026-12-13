using ClinicRegistry.Models;
using Microsoft.AspNetCore.Identity;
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

        // Ще 9 лікарів різних спеціальностей (перші три додає міграція InitialCreate).
        // Додаємо тільки тих, кого ще немає (перевіряємо за ПІБ)
        var moreDoctors = new List<Doctor>
        {
            new() { FullName = "Шевченко Андрій Олександрович", Specialty = "терапевт",       Cabinet = 102 },
            new() { FullName = "Литвиненко Ірина Павлівна",     Specialty = "педіатр",        Cabinet = 115 },
            new() { FullName = "Ткаченко Олег Вікторович",      Specialty = "хірург",         Cabinet = 120 },
            new() { FullName = "Савченко Марія Юріївна",        Specialty = "офтальмолог",    Cabinet = 214 },
            new() { FullName = "Гончаренко Василь Петрович",    Specialty = "отоларинголог",  Cabinet = 218 },
            new() { FullName = "Бондар Людмила Степанівна",     Specialty = "ендокринолог",   Cabinet = 301 },
            new() { FullName = "Поліщук Тетяна Миколаївна",     Specialty = "дерматолог",     Cabinet = 305 },
            new() { FullName = "Козак Роман Ігорович",          Specialty = "травматолог",    Cabinet = 122 },
            new() { FullName = "Мазур Оксана Володимирівна",    Specialty = "кардіолог",      Cabinet = 206 },
        };
        foreach (var d in moreDoctors)
        {
            if (!db.Doctors.Any(x => x.FullName == d.FullName))
                db.Doctors.Add(d);
        }
        db.SaveChanges();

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

    // Ролі Admin і User та два демо-користувачі.
    // Паролі НЕ зберігаються в коді: їх беремо з секретів користувача (dotnet user-secrets)
    public static async Task SeedUsersAsync(IServiceProvider services, IConfiguration config, ILogger logger)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { "Admin", "User" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        await CreateUserAsync(userManager, logger, "admin@clinic.local", config["Seed:AdminPassword"], "Admin");
        await CreateUserAsync(userManager, logger, "user@clinic.local", config["Seed:UserPassword"], "User");
    }

    private static async Task CreateUserAsync(UserManager<IdentityUser> users, ILogger logger,
                                              string email, string? password, string role)
    {
        if (await users.FindByEmailAsync(email) != null) return;   // вже є
        if (string.IsNullOrEmpty(password))
        {
            logger.LogWarning("Пароль для {Email} не задано в секретах - користувача не створено", email);
            return;
        }
        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await users.CreateAsync(user, password);
        if (result.Succeeded)
            await users.AddToRoleAsync(user, role);
        else
            logger.LogWarning("Не вдалося створити {Email}: {Errors}", email,
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
