namespace ClinicRegistry.Services;

// Налаштування поліклініки з appsettings.json (розділ "Clinic").
// Їх можна змінити без перекомпіляції програми
public class ClinicOptions
{
    public const string Section = "Clinic";

    public string Name { get; set; } = "Поліклініка";
    public string Phone { get; set; } = "";
    public int DefaultPageSize { get; set; } = 5;   // скільки пацієнтів на сторінці за замовчуванням
    public int WorkDayStart { get; set; } = 8;      // початок прийому (година)
    public int WorkDayEnd { get; set; } = 17;       // кінець прийому (година)
    public int SlotMinutes { get; set; } = 30;      // тривалість одного прийому, хв
}
