using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ClinicRegistry.Models;

// Запис на прийом до лікаря (додаткова функція варіанта 7)
public class Appointment
{
    public int Id { get; set; }

    [Display(Name = "Лікар")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть лікаря.")]
    public int DoctorId { get; set; }

    [Display(Name = "Лікар")]
    public Doctor? Doctor { get; set; }

    [Display(Name = "Дата і час прийому")]
    [Required(ErrorMessage = "Вкажіть дату і час прийому.")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
    public DateTime VisitTime { get; set; }

    [Display(Name = "ПІБ пацієнта")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "{0} має містити від {2} до {1} символів.")]
    public string PatientName { get; set; } = "";

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Телефон має бути у форматі +380XXXXXXXXX.")]
    [StringLength(13)]
    public string Phone { get; set; } = "";

    [Display(Name = "Скарга")]
    [StringLength(200, ErrorMessage = "{0} – не більше {1} символів.")]
    public string? Complaint { get; set; }

    // Хто створив запис (Id користувача з таблиці AspNetUsers). Користувач бачить лише свої записи.
    // [BindNever] - з форми це поле підставити не можна (заповнюємо самі з cookie входу)
    [BindNever, ValidateNever]
    [StringLength(450)]
    public string UserId { get; set; } = "";

    [BindNever, ValidateNever]
    [StringLength(256)]
    public string? UserEmail { get; set; }
}
