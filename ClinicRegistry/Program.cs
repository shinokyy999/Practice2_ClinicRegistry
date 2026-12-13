using ClinicRegistry.Data;
using ClinicRegistry.Services;
using Microsoft.EntityFrameworkCore;

// Створюємо "будівельника" застосунку, він читає налаштування (appsettings.json, launchSettings.json)
var builder = WebApplication.CreateBuilder(args);

// Українські літери в консолі (інакше в журналі будуть знаки питання)
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Журналювання: пишемо в консоль і у вікно Output (Debug). Рівні - в розділі "Logging" appsettings.json
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Реєструємо сервіс Razor Pages (без нього сторінки не працюватимуть)
builder.Services.AddRazorPages();

// Реєструємо контекст бази даних. Рядок підключення беремо з appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Налаштування поліклініки з розділу "Clinic" -> клас ClinicOptions (IOptions<ClinicOptions>)
builder.Services.Configure<ClinicOptions>(builder.Configuration.GetSection(ClinicOptions.Section));

// Сервісний шар. Scoped - один об'єкт на один HTTP-запит (як і DbContext)
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();

// Збираємо застосунок. Далі налаштовуємо конвеєр middleware
var app = builder.Build();

// При запуску: застосовуємо міграції і заповнюємо базу, якщо вона порожня
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(db);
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

// Перенаправляємо запити з http на https
app.UseHttpsRedirection();

// Визначаємо, яка сторінка відповідає запиту
app.UseRouting();

// Перевірка прав доступу (поки не використовуємо, але залишаємо)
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
