using System.Text;
using ClinicRegistry.Data;
using ClinicRegistry.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClinicRegistry.Pages.Patients;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public IndexModel(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // Усі параметри приходять з адреси (?Search=...&DoctorId=...), тому SupportsGet = true
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }     // пошук за прізвищем
    [BindProperty(SupportsGet = true)] public int? DoctorId { get; set; }      // фільтр "лікар"
    [BindProperty(SupportsGet = true)] public int? AgeFrom { get; set; }       // вік від
    [BindProperty(SupportsGet = true)] public int? AgeTo { get; set; }         // вік до
    [BindProperty(SupportsGet = true)] public string? SortOrder { get; set; }  // name, name_desc, birth, birth_desc
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1; // номер сторінки
    [BindProperty(SupportsGet = true)] public int PageSize { get; set; } = 5;  // записів на сторінці
    [BindProperty(SupportsGet = true)] public string? Mode { get; set; }       // table або cards

    public PaginatedList<Patient> Patients { get; set; } = default!;
    public SelectList DoctorOptions { get; set; } = default!;
    public string? Sql { get; set; }   // текст SQL-запиту (показуємо тільки в Development)

    public static readonly int[] PageSizes = { 5, 10, 20 };

    public async Task OnGetAsync()
    {
        if (!PageSizes.Contains(PageSize)) PageSize = 5;

        // Список лікарів для фільтра
        var doctors = await _context.Doctors.OrderBy(d => d.FullName).ToListAsync();
        DoctorOptions = new SelectList(doctors, "Id", "FullTitle", DoctorId);

        // Будуємо запит по кроках. Поки ми не викликали ToListAsync/CountAsync, до бази нічого не йде
        IQueryable<Patient> query = _context.Patients.Include(p => p.Doctor).AsNoTracking();

        // 1) Пошук за прізвищем (ПІБ починається з прізвища, тому шукаємо в FullName)
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(p => p.FullName.Contains(Search.Trim()));

        // 2) Фільтр за лікарем
        if (DoctorId.HasValue)
            query = query.Where(p => p.DoctorId == DoctorId);

        // 3) Фільтр за віком: переводимо вік у дати народження
        if (AgeFrom.HasValue && AgeTo.HasValue && AgeFrom > AgeTo)
        {
            ModelState.AddModelError(string.Empty, "Вік «від» не може бути більшим за вік «до».");
        }
        else
        {
            var today = DateTime.Today;
            if (AgeFrom.HasValue)   // вік >= AgeFrom  ->  народився не пізніше ніж AgeFrom років тому
                query = query.Where(p => p.BirthDate <= today.AddYears(-AgeFrom.Value));
            if (AgeTo.HasValue)     // вік <= AgeTo    ->  народився пізніше ніж (AgeTo + 1) років тому
                query = query.Where(p => p.BirthDate > today.AddYears(-(AgeTo.Value + 1)));
        }

        // 4) Сортування (для Skip/Take порядок обов'язковий)
        query = SortOrder switch
        {
            "name_desc"  => query.OrderByDescending(p => p.FullName),
            "birth"      => query.OrderBy(p => p.BirthDate),
            "birth_desc" => query.OrderByDescending(p => p.BirthDate),
            _            => query.OrderBy(p => p.FullName)
        };

        // 5) Посторінкове виведення
        Patients = await PaginatedList<Patient>.CreateAsync(query, PageIndex, PageSize);

        // SQL, який EF Core згенерував для цієї сторінки (JOIN, WHERE, ORDER BY, OFFSET ... FETCH)
        if (_env.IsDevelopment())
            Sql = query.Skip((Patients.PageIndex - 1) * PageSize).Take(PageSize).ToQueryString();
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
        d["PageSize"] = PageSize.ToString();
        string? s = sort ?? SortOrder;
        if (!string.IsNullOrEmpty(s)) d["SortOrder"] = s;
        d["PageIndex"] = (page ?? 1).ToString();
        return d;
    }

    // Експорт у CSV: /Patients?handler=Export
    public async Task<IActionResult> OnGetExportAsync()
    {
        var list = await _context.Patients.Include(p => p.Doctor).OrderBy(p => p.FullName).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Id;ПІБ;Лікар;Дата народження;Телефон;Номер картки");
        foreach (var p in list)
            sb.AppendLine($"{p.Id};{p.FullName};{p.Doctor?.FullName};{p.BirthDate:dd.MM.yyyy};{p.Phone};{p.CardNumber}");

        // UTF-8 з BOM, щоб Excel правильно показав українські літери
        byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "patients.csv");
    }
}
