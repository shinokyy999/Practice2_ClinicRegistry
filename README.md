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
| Гість | головна, «Про нас», «Контакти», картки лікарів з фільтром за спеціальністю (12 лікарів), реєстрація і вхід |
| User | усе, що гість, + запис на прийом, «Мої записи», скасування власного запису |
| Admin | усе + пацієнти (CRUD, пошук, фільтри, сортування, сторінки, архів, CSV), лікарі (CRUD), статистика, усі записи на прийом |

Додаткова функція варіанта – **запис на прийом**: не можна записатися на минулий час, на вихідний, поза робочими годинами або на час, який у лікаря вже зайнятий.

## Знімки екрана

| Головна сторінка | Лікарі: картки і фільтр за спеціальністю |
|---|---|
| ![Головна](docs/img/home.png) | ![Лікарі](docs/img/doctors.png) |
| **Пацієнти: пошук, фільтри, сторінки** | **Запис на прийом** |
| ![Пацієнти](docs/img/patients.png) | ![Запис на прийом](docs/img/appointment.png) |
| **Статистика** | **User відкрив сторінку адміністратора** |
| ![Статистика](docs/img/reports.png) | ![Доступ заборонено](docs/img/access_denied.png) |
| **Конфлікт паралельних змін** | **Телефон, 375 px** |
| ![Конфлікт](docs/img/conflict.png) | <img src="docs/img/mobile.png" width="200" alt="Мобільна версія"> |

Схема бази даних і карта сайту:

![Схема бази даних](docs/img/schema.png)

![Карта сайту](docs/img/sitemap.png)

## Як перевірити (5 хвилин)

1. Запустити застосунок (розділ «Як запустити»), відкрити головну сторінку.
2. **Гість:** відкрити `/Patients` – має перекинути на сторінку входу; у «Лікарях» немає кнопок змінення.
3. **User** (`user@clinic.local`): «Запис на прийом» → лікар, найближчий робочий день 10:00 → «Вас записано…». Повторити той самий час – «Цей час у лікаря вже зайнятий». Ввести адресу `/Patients/Delete/1` – «Доступ заборонено».
4. **Admin** (`admin@clinic.local`): «Пацієнти» → пошук «ко», фільтр за лікарем, сортування за датою, «Наступна» – параметри зберігаються. Додати пацієнта з номером картки `10000001` – помилка «вже існує». «Статистика» – таблиця по лікарях.
5. Неіснуюча адреса, наприклад `/Patients/Details/9999`, – сторінка 404.

Повний перелік перевірок – [docs/TestCases.md](docs/TestCases.md). Паролі демо-користувачів задаються в секретах (див. нижче) і в репозиторії не зберігаються.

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
├── docs/img/                знімки екрана для README
└── migrations.sql           SQL-скрипт усіх міграцій
```

## Як запустити

Покрокова інструкція з розв'язанням типових помилок – у файлі [ЗАПУСК.md](ЗАПУСК.md). Якщо база «зависла», допомагає скрипт `start-db.ps1`.

Коротко:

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
