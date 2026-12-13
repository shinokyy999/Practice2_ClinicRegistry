using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicRegistry.Models;

// Пацієнт поліклініки (основна сутність, сторона "багато")
public class Patient
{
    public int Id { get; set; }

    [Display(Name = "ПІБ")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "{0} має містити від {2} до {1} символів.")]
    public string FullName { get; set; } = "";

    [Display(Name = "Дата народження")]
    [Required(ErrorMessage = "Вкажіть дату народження.")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
    [NotInFuture]
    public DateTime BirthDate { get; set; }

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(13)]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Телефон має бути у форматі +380XXXXXXXXX.")]
    public string Phone { get; set; } = "";

    [Display(Name = "Номер картки")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(8)]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "Номер картки – рівно 8 цифр.")]
    public string CardNumber { get; set; } = "";

    [Display(Name = "В архіві")]
    public bool IsArchived { get; set; }

    // Коли картку створено (додано другою міграцією AddCreatedAt)
    [Display(Name = "Картку створено")]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
    public DateTime CreatedAt { get; set; }

    // Зовнішній ключ на лікаря
    [Display(Name = "Лікар")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть лікаря.")]
    public int DoctorId { get; set; }

    // Навігаційна властивість: сам лікар (заповнюється через Include)
    [Display(Name = "Лікар")]
    public Doctor? Doctor { get; set; }

    // Маркер паралельності (стовпець rowversion). База сама змінює його при кожному UPDATE.
    // Якщо двоє редагують один запис, другий отримає повідомлення про конфлікт.
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Вік рахуємо з дати народження ([NotMapped] - у базі такого стовпця немає)
    [NotMapped]
    [Display(Name = "Вік")]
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
