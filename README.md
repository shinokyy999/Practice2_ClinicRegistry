# Електронна реєстратура поліклініки (ClinicRegistry)

Навчальний веб-застосунок, практикум 2 «Розроблення веб-застосунків на платформі ASP.NET Core Razor Pages», варіант 7.

Сайт допомагає вести облік лікарів і пацієнтів поліклініки. Користувач може записатися на прийом до лікаря онлайн, а адміністратор веде картки пацієнтів і бачить статистику.

## Технології

- .NET 10, ASP.NET Core Razor Pages
- Entity Framework Core 10 + SQL Server LocalDB (міграції)
- ASP.NET Core Identity (вхід, реєстрація, ролі Admin і User)
- Bootstrap 5, jQuery Validation (перевірка форм у браузері)

## Можливості

| Хто | Що може |
|---|---|
| Гість | головна, «Про нас», «Контакти», список лікарів, реєстрація і вхід |
| User | усе, що гість, + запис на прийом, «Мої записи», скасування власного запису |
| Admin | усе + пацієнти (CRUD, пошук, фільтри, сортування, сторінки, архів, CSV), лікарі (CRUD), статистика, усі записи на прийом |

Додаткова функція варіанта – **запис на прийом**: не можна записатися на минулий час, на вихідний, поза робочими годинами або на час, який у лікаря вже зайнятий.

## Структура

```
Practice2_ClinicRegistry/
├── ClinicRegistry/          проєкт Razor Pages
│   ├── Data/                AppDbContext, DbInitializer (міграції, демо-дані, ролі)
│   ├── Migrations/          міграції EF Core
│   ├── Models/              Patient, Doctor, Appointment, PaginatedList, NotInFutureAttribute
│   ├── Services/            сервісний шар: IPatientService, IDoctorService, IAppointmentService, ClinicOptions
│   ├── Pages/
│   │   ├── Patients/        CRUD пацієнтів (тільки Admin)
│   │   ├── Doctors/         список, CRUD лікарів, сторінка /Doctors/Info/{specialty}
│   │   ├── Appointments/    запис на прийом (після входу)
│   │   ├── Reports/         статистика (GroupBy)
│   │   ├── Account/         Login, Register, Logout, AccessDenied
│   │   └── Shared/          _Layout, _Menu
│   └── wwwroot/             css, js, бібліотеки
├── static/                  статичні HTML-сторінки (день 1)
├── docs/TestCases.md        тест-кейси (день 11)
└── migrations.sql           SQL-скрипт усіх міграцій
```

## Як запустити

1. Встановити .NET 10 SDK і SQL Server Express LocalDB (входить у Visual Studio).
2. Задати паролі демо-користувачів у секретах (вони не зберігаються в репозиторії):
   ```
   cd ClinicRegistry
   dotnet user-secrets set "Seed:AdminPassword" "<пароль адміністратора>"
   dotnet user-secrets set "Seed:UserPassword" "<пароль користувача>"
   ```
   Пароль: не менше 8 символів, великі й малі літери та цифра.
3. Запустити (F5 у Visual Studio або `dotnet run`). База `ClinicRegistryDb` створиться сама: застосуються міграції, додадуться лікарі, пацієнти, ролі та користувачі `admin@clinic.local` і `user@clinic.local`.
4. Або створити базу вручну: `dotnet ef database update`.

## Публікація

```
dotnet publish ClinicRegistry -c Release -o ./publish
cd publish
$env:ASPNETCORE_ENVIRONMENT = "Production"
$env:ConnectionStrings__DefaultConnection = "Server=(localdb)\MSSQLLocalDB;Database=ClinicRegistryDb;Trusted_Connection=True"
dotnet ClinicRegistry.dll --urls "http://localhost:5050"
```

## Налаштування

Розділ `Clinic` в `appsettings.json`: назва і телефон поліклініки, кількість записів на сторінці, години прийому, тривалість прийому.

## Карта сайту

- `/` – головна
- `/Doctors`, `/Doctors/Details/{id}`, `/Doctors/Info/{specialty}` – лікарі
- `/Appointments`, `/Appointments/Create` – запис на прийом
- `/Patients`, `/Patients/Create`, `/Patients/Edit/{id}`, `/Patients/Details/{id}`, `/Patients/Delete/{id}` – пацієнти
- `/Reports` – статистика
- `/Account/Login`, `/Account/Register` – вхід і реєстрація
- `/About`, `/Contacts`, `/Stats/Year/{year}`, `/ping`

## Гілки і коміти

Кожен день практики – окремі коміти (`День 1` … `День 12`), з дня 7 – окремі гілки `day07`…`day12`, злиті в `main`. Виправлення після тестування – коміти «Виправлено: …». Версія для захисту – тег `v1.0`.
