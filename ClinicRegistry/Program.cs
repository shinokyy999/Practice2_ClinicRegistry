using ClinicRegistry.Data;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// Створюємо "будівельника" застосунку, він читає налаштування (appsettings.json, launchSettings.json)
var builder = WebApplication.CreateBuilder(args);

// Українські літери в консолі (інакше в журналі будуть знаки питання)
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Журналювання: пишемо в консоль і у вікно Output (Debug). Рівні - в розділі "Logging" appsettings.json
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Razor Pages + правила доступу до сторінок
builder.Services.AddRazorPages(options =>
{
    // Список пацієнтів і статистика - тільки адміністратор
    options.Conventions.AuthorizeFolder("/Patients", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Reports", "AdminOnly");
    // Лікарів бачать усі, а змінювати може тільки адміністратор
    options.Conventions.AuthorizePage("/Doctors/Create", "AdminOnly");
    options.Conventions.AuthorizePage("/Doctors/Edit", "AdminOnly");
    options.Conventions.AuthorizePage("/Doctors/Delete", "AdminOnly");
    // Запис на прийом - тільки після входу
    options.Conventions.AuthorizeFolder("/Appointments");
});

// Реєструємо контекст бази даних. Рядок підключення беремо з appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity: користувачі і ролі зберігаються в тій самій базі
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;              // пароль не коротший за 8 символів
        options.Password.RequireNonAlphanumeric = false;  // спецсимвол не обов'язковий
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;      // після 5 помилок - блокування на 5 хв
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<UkrainianIdentityErrors>();        // помилки українською

// Куди відправляти, якщо потрібен вхід або немає прав
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Політика "AdminOnly" - користувач має бути в ролі Admin
builder.Services.AddAuthorization(options =>
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin")));

// Налаштування поліклініки з розділу "Clinic" -> клас ClinicOptions (IOptions<ClinicOptions>)
builder.Services.Configure<ClinicOptions>(builder.Configuration.GetSection(ClinicOptions.Section));

// Сервісний шар. Scoped - один об'єкт на один HTTP-запит (як і DbContext)
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

// Збираємо застосунок. Далі налаштовуємо конвеєр middleware
var app = builder.Build();

// При запуску: міграції, демо-дані, ролі та демо-користувачі
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(db);
    await DbInitializer.SeedUsersAsync(scope.ServiceProvider, app.Configuration, app.Logger);
}

// Власний middleware: пише в журнал метод, шлях, код відповіді і час обробки запиту
app.Use(async (context, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew(); // запускаємо секундомір
    await next(context);                              // передаємо запит далі по конвеєру
    app.Logger.LogInformation("{Method} {Path} -> {Status} ({Ms} мс)",
        context.Request.Method, context.Request.Path,
        context.Response.StatusCode, sw.ElapsedMilliseconds);
});

// Якщо режим не Development (тобто Production) - показуємо просту сторінку помилки
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error"); // при помилці переходимо на сторінку /Error
    app.UseHsts();                     // кажемо браузеру завжди ходити по HTTPS
}

// Для кодів 404, 403 тощо показуємо нашу сторінку /StatusCode/404
app.UseStatusCodePagesWithReExecute("/StatusCode/{0}");

// Перенаправляємо запити з http на https
app.UseHttpsRedirection();

// Визначаємо, яка сторінка відповідає запиту
app.UseRouting();

// Хто це? (читаємо cookie входу)  ->  Чи можна йому сюди? (ролі, політики)
app.UseAuthentication();
app.UseAuthorization();

// Віддаємо статичні файли з папки wwwroot (css, js, картинки)
app.MapStaticAssets();

// Підключаємо всі сторінки з папки Pages
app.MapRazorPages()
   .WithStaticAssets();

// Проста кінцева точка без сторінки: /ping повертає текст з часом
app.MapGet("/ping", () => $"pong {DateTime.Now:HH:mm:ss}");

// Запускаємо застосунок і чекаємо запити
app.Run();
