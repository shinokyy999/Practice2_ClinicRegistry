using ClinicRegistry.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Data;

// Контекст бази даних: через нього працюємо з таблицями.
// IdentityDbContext додає таблиці користувачів і ролей (AspNetUsers, AspNetRoles, AspNetUserRoles ...)
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Doctor> Doctors => Set<Doctor>();             // таблиця Doctors
    public DbSet<Patient> Patients => Set<Patient>();          // таблиця Patients
    public DbSet<Appointment> Appointments => Set<Appointment>(); // таблиця Appointments

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Обов'язково: налаштування таблиць Identity
        base.OnModelCreating(modelBuilder);

        // Номер картки пацієнта має бути унікальним
        modelBuilder.Entity<Patient>()
            .HasIndex(p => p.CardNumber)
            .IsUnique();

        // Дату створення картки заповнює сама база (поточна дата сервера)
        modelBuilder.Entity<Patient>()
            .Property(p => p.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        // Зв'язок "один лікар - багато пацієнтів".
        // Restrict: не можна видалити лікаря, у якого є пацієнти
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.Doctor)
            .WithMany(d => d.Patients)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Записи на прийом: теж Restrict, а один лікар не може мати два записи на той самий час
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany()
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>()
            .HasIndex(a => new { a.DoctorId, a.VisitTime })
            .IsUnique();

        // Початкові дані (3 лікарі)
        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { Id = 1, FullName = "Мельник Ольга Василівна",  Specialty = "терапевт",  Cabinet = 101 },
            new Doctor { Id = 2, FullName = "Бойко Сергій Миколайович", Specialty = "кардіолог", Cabinet = 205 },
            new Doctor { Id = 3, FullName = "Кравець Наталія Іванівна", Specialty = "невролог",  Cabinet = 210 }
        );

        // Початкові дані (10 пацієнтів). Дати фіксовані, бо DateTime.Now тут не можна
        modelBuilder.Entity<Patient>().HasData(
            new Patient { Id = 1,  FullName = "Коваленко Іван Петрович",   BirthDate = new DateTime(1958, 2, 14),  Phone = "+380501112233", CardNumber = "10000001", DoctorId = 1, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 2,  FullName = "Сидоренко Марія Олегівна",  BirthDate = new DateTime(1990, 7, 3),   Phone = "+380672223344", CardNumber = "10000002", DoctorId = 2, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 3,  FullName = "Ткаченко Олег Іванович",    BirthDate = new DateTime(1975, 11, 21), Phone = "+380933334455", CardNumber = "10000003", DoctorId = 1, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 4,  FullName = "Литвин Анна Сергіївна",     BirthDate = new DateTime(2001, 5, 9),   Phone = "+380664445566", CardNumber = "10000004", DoctorId = 3, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 5,  FullName = "Гончар Петро Миколайович",  BirthDate = new DateTime(1949, 1, 30),  Phone = "+380505556677", CardNumber = "10000005", DoctorId = 2, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 6,  FullName = "Савчук Ірина Василівна",    BirthDate = new DateTime(1985, 9, 17),  Phone = "+380976667788", CardNumber = "10000006", DoctorId = 3, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 7,  FullName = "Бондар Василь Андрійович",  BirthDate = new DateTime(1962, 4, 2),   Phone = "+380687778899", CardNumber = "10000007", DoctorId = 1, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 8,  FullName = "Остапенко Юлія Романівна",  BirthDate = new DateTime(2004, 12, 25), Phone = "+380638889900", CardNumber = "10000008", DoctorId = 2, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 9,  FullName = "Шевчук Андрій Олегович",    BirthDate = new DateTime(1955, 8, 8),   Phone = "+380951231231", CardNumber = "10000009", DoctorId = 2, CreatedAt = new DateTime(2026, 12, 1) },
            new Patient { Id = 10, FullName = "Кузьменко Дарина Ігорівна", BirthDate = new DateTime(1998, 3, 19),  Phone = "+380731112244", CardNumber = "10000010", DoctorId = 3, CreatedAt = new DateTime(2026, 12, 1) }
        );
    }
}
