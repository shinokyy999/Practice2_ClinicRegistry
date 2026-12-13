using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicRegistry.Models;

// Лікар (пов'язана сутність, сторона "один")
public class Doctor
{
    public int Id { get; set; }

    [Display(Name = "ПІБ лікаря")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(100, MinimumLength = 5, ErrorMessage = "{0} має містити від {2} до {1} символів.")]
    public string FullName { get; set; } = "";

    [Display(Name = "Спеціальність")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(50)]
    public string Specialty { get; set; } = "";

    [Display(Name = "Кабінет")]
    [Range(1, 999, ErrorMessage = "{0} – число від {1} до {2}.")]
    public int Cabinet { get; set; }

    // Усі пацієнти цього лікаря (сторона "багато")
    public List<Patient> Patients { get; set; } = new();

    // Для випадаючих списків: "ПІБ (спеціальність)". У базі такого стовпця немає
    [NotMapped]
    public string FullTitle => $"{FullName} ({Specialty})";

    // Ініціали для кружечка-аватара: "Мельник Ольга Василівна" -> "МО"
    public static string MakeInitials(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(parts.Take(2).Select(p => char.ToUpper(p[0])));
    }
}
