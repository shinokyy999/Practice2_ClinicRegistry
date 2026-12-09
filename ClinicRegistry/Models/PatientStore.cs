namespace ClinicRegistry.Models;

// Просте сховище пацієнтів у пам'яті (дані зникають після перезапуску)
public static class PatientStore
{
    private static readonly List<Patient> _patients = new()
    {
        new() { Id = 1, FullName = "Коваленко Іван Петрович",   DoctorName = "Мельник О.В.", BirthDate = new DateTime(1958, 2, 14),  Phone = "+380501112233", CardNumber = "10000001" },
        new() { Id = 2, FullName = "Сидоренко Марія Олегівна",  DoctorName = "Бойко С.М.",   BirthDate = new DateTime(1990, 7, 3),   Phone = "+380672223344", CardNumber = "10000002" },
        new() { Id = 3, FullName = "Ткаченко Олег Іванович",    DoctorName = "Мельник О.В.", BirthDate = new DateTime(1975, 11, 21), Phone = "+380933334455", CardNumber = "10000003" },
        new() { Id = 4, FullName = "Литвин Анна Сергіївна",     DoctorName = "Кравець Н.І.", BirthDate = new DateTime(2001, 5, 9),   Phone = "+380664445566", CardNumber = "10000004" },
        new() { Id = 5, FullName = "Гончар Петро Миколайович",  DoctorName = "Бойко С.М.",   BirthDate = new DateTime(1949, 1, 30),  Phone = "+380505556677", CardNumber = "10000005" },
        new() { Id = 6, FullName = "Савчук Ірина Василівна",    DoctorName = "Кравець Н.І.", BirthDate = new DateTime(1985, 9, 17),  Phone = "+380976667788", CardNumber = "10000006" },
        new() { Id = 7, FullName = "Бондар Василь Андрійович",  DoctorName = "Мельник О.В.", BirthDate = new DateTime(1962, 4, 2),   Phone = "+380687778899", CardNumber = "10000007" },
        new() { Id = 8, FullName = "Остапенко Юлія Романівна",  DoctorName = "Бойко С.М.",   BirthDate = new DateTime(2004, 12, 25), Phone = "+380638889900", CardNumber = "10000008" },
    };

    // Список лікарів для випадного списку у формі
    public static readonly string[] Doctors = { "Мельник О.В.", "Бойко С.М.", "Кравець Н.І." };

    public static List<Patient> GetAll() => _patients;

    public static Patient? Find(int id) => _patients.FirstOrDefault(p => p.Id == id);

    public static void Add(Patient p)
    {
        // новий Id = найбільший Id + 1
        p.Id = _patients.Count == 0 ? 1 : _patients.Max(x => x.Id) + 1;
        _patients.Add(p);
    }

    public static bool Remove(int id)
    {
        var p = Find(id);
        if (p == null) return false;
        _patients.Remove(p);
        return true;
    }
}
