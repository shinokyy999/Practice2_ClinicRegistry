using System.Text;
using ClinicRegistry.Models;
using ClinicRegistry.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;

namespace ClinicRegistry.Pages.Patients;

public class IndexModel : PageModel
{
    private readonly IPatientService _patients;
    private readonly IDoctorService _doctors;
    private readonly IWebHostEnvironment _env;
    private readonly ClinicOptions _options;

    // Сервіси приходять через конструктор (DI). Сторінка не працює з базою напряму
    public IndexModel(IPatientService patients, IDoctorService doctors,
                      IWebHostEnvironment env, IOptions<ClinicOptions> options)
    {
        _patients = patients;
        _doctors = doctors;
        _env = env;
        _options = options.Value;
    }

    // Усі параметри приходять з адреси (?Search=...&DoctorId=...), тому SupportsGet = true
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }     // пошук за прізвищем
    [BindProperty(SupportsGet = true)] public int? DoctorId { get; set; }      // фільтр "лікар"
    [BindProperty(SupportsGet = true)] public int? AgeFrom { get; set; }       // вік від
    [BindProperty(SupportsGet = true)] public int? AgeTo { get; set; }         // вік до
    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }  // name, name_desc, birth, birth_desc
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1; // номер сторінки
    [BindProperty(SupportsGet = true)] public int? PageSize { get; set; }      // записів на сторінці
    [BindProperty(SupportsGet = true)] public string? Mode { get; set; }       // table або cards

    public PaginatedList<Patient> Patients { get; set; } = default!;
    public SelectList DoctorOptions { get; set; } = default!;
    public string? Sql { get; set; }   // текст SQL-запиту (показуємо тільки в Development)

    public static readonly int[] PageSizes = { 5, 10, 20 };

    public async Task OnGetAsync()
    {
        // Розмір сторінки: з адреси, а якщо немає - з налаштувань (appsettings.json)
        if (PageSize == null || !PageSizes.Contains(PageSize.Value))
            PageSize = _options.DefaultPageSize;

        DoctorOptions = new SelectList(await _doctors.GetAllAsync(), "Id", "FullTitle", DoctorId);

        // Якщо вік «від» більший за «до» - показуємо помилку і шукаємо без фільтра віку.
        // Значення в полях форми залишаються, щоб користувач міг їх виправити
        bool badAge = AgeFrom.HasValue && AgeTo.HasValue && AgeFrom > AgeTo;
        if (badAge)
            ModelState.AddModelError(string.Empty, "Вік «від» не може бути більшим за вік «до».");

        var filter = new PatientFilter
        {
            Search = Search, DoctorId = DoctorId,
            AgeFrom = badAge ? null : AgeFrom, AgeTo = badAge ? null : AgeTo,
            SortOrder = SortOrder, PageIndex = PageIndex, PageSize = PageSize.Value
        };
        var (page, sql) = await _patients.GetPageAsync(filter);
        Patients = page;
        if (_env.IsDevelopment()) Sql = sql;
    }

    // Наступний напрям сортування для заголовка стовпця
    public string NextSort(string column) =>
        (SortOrder ?? "name") == column ? column + "_desc" : column;

    // Стрілка ▲ або ▼ біля заголовка, за яким зараз сортуємо
    public string Arrow(string column)
    {
        string current = SortOrder ?? "name";
        if (current == column) return "▲";
        if (current == column + "_desc") return "▼";
        return "";
    }

    // Усі поточні параметри адреси - щоб пошук, фільтр і сортування не губились при переходах
    public Dictionary<string, string> Route(string? sort = null, int? page = null, string? mode = null)
    {
        var d = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Search)) d["Search"] = Search;
        if (DoctorId.HasValue) d["DoctorId"] = DoctorId.Value.ToString();
        if (AgeFrom.HasValue) d["AgeFrom"] = AgeFrom.Value.ToString();
        if (AgeTo.HasValue) d["AgeTo"] = AgeTo.Value.ToString();
        string? m = mode ?? Mode;
        if (!string.IsNullOrEmpty(m)) d["Mode"] = m;
        d["PageSize"] = PageSize.ToString()!;
        string? s = sort ?? SortOrder;
        if (!string.IsNullOrEmpty(s)) d["SortOrder"] = s;
        d["PageIndex"] = (page ?? 1).ToString();
        return d;
    }

    // Експорт у CSV: /Patients?handler=Export
    public async Task<IActionResult> OnGetExportAsync()
    {
        var list = await _patients.GetAllAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Id;ПІБ;Лікар;Дата народження;Телефон;Номер картки");
        foreach (var p in list)
            sb.AppendLine($"{p.Id};{p.FullName};{p.Doctor?.FullName};{p.BirthDate:dd.MM.yyyy};{p.Phone};{p.CardNumber}");

        // UTF-8 з BOM, щоб Excel правильно показав українські літери
        byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "patients.csv");
    }
}
