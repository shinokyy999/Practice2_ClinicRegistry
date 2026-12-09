# Електронна реєстратура поліклініки (ClinicRegistry)

Навчальна практика 1 (ОК32), практикум 2 «Розроблення веб-застосунків на платформі ASP.NET Core Razor Pages».

- Варіант: 7 – «Електронна реєстратура поліклініки» (сутності Doctor, Patient)
- Автор: [Прізвище Ім'я], група [група]

## Структура

- `static/` – статичні сторінки дня 1 (HTML + CSS)
- `ClinicRegistry/` – проєкт ASP.NET Core Razor Pages (.NET 10, EF Core, SQL Server LocalDB)
- `ClinicRegistry/Models` – класи Doctor, Patient, атрибут NotInFuture
- `ClinicRegistry/Data` – AppDbContext, DbInitializer
- `ClinicRegistry/Migrations` – міграції InitialCreate, AddCreatedAt
- `migrations.sql` – SQL-скрипт усіх міграцій

## Як запустити

```
cd ClinicRegistry
dotnet run
```

База даних `ClinicRegistryDb` створюється автоматично при першому запуску (міграції + тестові дані).
Команди міграцій (Package Manager Console у Visual Studio): `Add-Migration InitialCreate`, `Update-Database`.
Або через CLI: `dotnet tool restore`, `dotnet ef database update`.


## Карта сайту

| Сторінка | URL |
|---|---|
| Головна | `/` |
| Пацієнти (список) | `/Patients` |
| Деталі пацієнта | `/Patients/Details/{id}` |
| Новий пацієнт | `/Patients/Create` |
| Редагування пацієнта | `/Patients/Edit/{id}` |
| Лікарі (список) | `/Doctors` |
| Інформація за спеціальністю | `/Doctors/Info/{specialty?}` |
| Статистика за рік | `/Stats/Year/{year}` (2000–2030) |
| Про нас | `/About` |
| Контакти | `/Contacts` |
| Перевірка сервера | `/ping` |
