using System.ComponentModel.DataAnnotations;

namespace ClinicRegistry.Models;

// Пацієнт поліклініки (основна сутність варіанта 7)
public class Patient
{
    public int Id { get; set; }

    [Display(Name = "ПІБ")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "{0} має містити від {2} до {1} символів.")]
    public string FullName { get; set; } = "";

    [Display(Name = "Лікар")]
    [Required(ErrorMessage = "Оберіть лікаря.")]
    public string DoctorName { get; set; } = "";

    [Display(Name = "Дата народження")]
    [Required(ErrorMessage = "Вкажіть дату народження.")]
    [DataType(DataType.Date)]
    [NotInFuture]
    public DateTime BirthDate { get; set; }

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Телефон має бути у форматі +380XXXXXXXXX.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Номер картки")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "Номер картки – рівно 8 цифр.")]
    public string CardNumber { get; set; } = "";

    [Display(Name = "В архіві")]
    public bool IsArchived { get; set; }

    // Вік рахуємо з дати народження (у базу не зберігається)
    public int Age
    {
        get
        {
            int age = DateTime.Today.Year - BirthDate.Year;
            if (BirthDate.Date > DateTime.Today.AddYears(-age)) age--; // ще не було дня народження
            return age;
        }
    }
}
