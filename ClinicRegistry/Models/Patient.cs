namespace ClinicRegistry.Models;

// Пацієнт поліклініки (основна сутність варіанта 7)
public class Patient
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";     // ПІБ
    public string DoctorName { get; set; } = "";   // лікар (поки просто рядок)
    public DateTime BirthDate { get; set; }        // дата народження
    public string Phone { get; set; } = "";        // телефон
    public string CardNumber { get; set; } = "";   // номер картки
    public bool IsArchived { get; set; }           // картка в архіві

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
