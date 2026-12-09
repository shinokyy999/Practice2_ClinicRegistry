using System.ComponentModel.DataAnnotations;

namespace ClinicRegistry.Models;

// Власний атрибут перевірки: дата не може бути пізніше сьогоднішнього дня
public class NotInFutureAttribute : ValidationAttribute
{
    public NotInFutureAttribute()
    {
        ErrorMessage = "Поле «{0}» не може містити дату з майбутнього.";
    }

    public override bool IsValid(object? value)
    {
        // Порожнє значення перевіряє [Required], тут вважаємо його правильним
        if (value is DateTime date)
            return date.Date <= DateTime.Today;
        return true;
    }
}
