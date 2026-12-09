using System.ComponentModel.DataAnnotations;

namespace ClinicRegistry.Models;

// Лікар (довідкова сутність, сторона "один")
public class Doctor
{
    public int Id { get; set; }

    [Display(Name = "ПІБ лікаря")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(100)]
    public string FullName { get; set; } = "";

    [Display(Name = "Спеціальність")]
    [Required(ErrorMessage = "Вкажіть {0}.")]
    [StringLength(50)]
    public string Specialty { get; set; } = "";

    [Display(Name = "Кабінет")]
    [Range(1, 999)]
    public int Cabinet { get; set; }

    // Усі пацієнти цього лікаря (сторона "багато")
    public List<Patient> Patients { get; set; } = new();
}
