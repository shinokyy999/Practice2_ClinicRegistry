namespace ClinicRegistry.Services;

// Умови пошуку пацієнтів (те, що користувач вибрав у формі над таблицею)
public class PatientFilter
{
    public string? Search { get; set; }      // частина ПІБ
    public int? DoctorId { get; set; }       // лікар
    public int? AgeFrom { get; set; }        // вік від
    public int? AgeTo { get; set; }          // вік до
    public string? SortOrder { get; set; }   // name, name_desc, birth, birth_desc
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 5;
}
