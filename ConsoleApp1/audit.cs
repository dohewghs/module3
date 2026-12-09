using Npgsql;
public record Doctor(int Id, string Name, string Specialty);
public record Patient(int Id, string Name, int BirthYear);
public record Appointment(int Id, int DoctorId, int PatientId, DateTime Date, decimal Cost);
public class ClinicRepository
{
    private readonly string _cs;
    public ClinicRepository(string cs) => _cs = cs;
    public List<Doctor> GetDoctors() =>
    Query("SELECT id, name, specialty FROM doctors",
    r => new Doctor(r.GetInt32(0), r.GetString(1), r.GetString(2)));
    public List<Patient> GetPatients() =>
    Query("SELECT id, name, birth_year FROM patients",
    r => new Patient(r.GetInt32(0), r.GetString(1), r.GetInt16(2)));
    public List<Appointment> GetAppointments() =>
    Query("SELECT id, doctor_id, patient_id, appointment_date, cost FROM appointments",
    r => new Appointment(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2),
    r.GetDateTime(3),
    r.IsDBNull(4) ? 0m : r.GetDecimal(4)));

    private List<T> Query<T>(string sql, Func<NpgsqlDataReader, T> map)
    {
        using var conn = new NpgsqlConnection(_cs);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        var list = new List<T>();
        while (r.Read()) list.Add(map(r));
        return list;
    }
}

public class ClinicReports
{
    private readonly ClinicRepository _repo;
    public ClinicReports(ClinicRepository repo) => _repo = repo;

    // Звіт 1. Для кожного лікаря: кількість прийомів і середня вартість прийому.
    // Вимоги: у звіті присутні всі лікарі; у середню входять лише прийоми з відомою
    // вартістю; якщо відомих вартостей немає, виводиться "-".
    public void DoctorStats()
    {
        var doctors = _repo.GetDoctors();
        var apps = _repo.GetAppointments();

        var stats = doctors
            .Join(apps, d => d.Id, a => a.DoctorId, (d, a) => new { d.Id, d.Name, a.Cost })
            .GroupBy(x => new { x.Id, x.Name })
            .Select(g => new { g.Key.Name, Count = g.Count(), Avg = g.Average(x => x.Cost) })
            .OrderBy(x => x.Name);

        foreach (var s in stats)
            Console.WriteLine($"{s.Name}: {s.Count} прийомів, середня {s.Avg:F2}");

        // Виправлений мною варіант
        // var stats = doctors
        //     .GroupJoin(
        //         apps,
        //         d => d.Id,
        //         a => a.DoctorId,
        //         (d, doctorApps) => new
        //         {
        //             d.Name,
        //             Count = doctorApps.Count(),
        //             // Average ігнорує null-елементи; якщо таких немає взагалі — поверне null
        //             Avg = doctorApps.Average(a => a.Cost)
        //         })
        //     .OrderBy(x => x.Name);

        // foreach (var s in stats)
        // {
        //     string avgText = s.Avg.HasValue ? $"{s.Avg.Value:F2}" : "-";
        //     Console.WriteLine($"{s.Name}: {s.Count} прийомів, середня {avgText}");
        // }
    }

    // Звіт 2. Топ-N лікарів за кількістю унікальних пацієнтів.
    // Вимоги: при однаковій кількості пацієнтів порядок за прізвищем (за алфавітом).
    public void TopDoctors(int n)
    {
        var top = _repo.GetDoctors()
            .GroupJoin(_repo.GetAppointments(), d => d.Id, a => a.DoctorId,
            (d, g) => new { d.Name, Patients = g.Select(a => a.PatientId).Distinct().Count() })
            .OrderByDescending(x => x.Patients)
            .Take(n);

        foreach (var t in top)
        Console.WriteLine($"{t.Name}: {t.Patients} унікальних пацієнтів");

        // var top = _repo.GetDoctors()
        //     .GroupJoin(
        //         _repo.GetAppointments(),
        //         d => d.Id,
        //         a => a.DoctorId,
        //         (d, g) => new
        //         {
        //             d.Name,
        //             Patients = g.Select(a => a.PatientId).Distinct().Count()
        //         })
        //     .OrderByDescending(x => x.Patients)
        //     .ThenBy(x => x.Name) // вторинне сортування при однаковій кількості
        //     .Take(n);
    }
    // Звіт 3. Кількість візитів кожного пацієнта.
    // Вимоги: кожен пацієнт окремо (у тому числі ті, хто не мав візитів).
    public void PatientVisits()
    {
        var apps = _repo.GetAppointments();

        var rows = _repo.GetPatients()
            .GroupBy(p => p.Name)
            .Select(g => new { Name = g.Key,
            Visits = apps.Count(a => g.Any(p => p.Id == a.PatientId)) })
            .OrderByDescending(x => x.Visits)
            .ThenBy(x => x.Name);

        foreach (var r in rows)
        Console.WriteLine($"{r.Name}: {r.Visits} візитів");

        // Виправлений варіант
        // var rows = patients
        // .GroupJoin(
        //     apps,
        //     p => p.Id,
        //     a => a.PatientId,
        //     (p, patientApps) => new
        //     {
        //         p.Id,
        //         p.Name,
        //         Visits = patientApps.Count()
        //     })
        // .OrderByDescending(x => x.Visits)
        // .ThenBy(x => x.Name);
    }
    // Звіт 4. Кількість і загальна сума прийомів за період від from до to
    // включно (весь останній день). Прийом без вартості додає 0 до суми.
    public (int Count, decimal Total) Period(DateTime from, DateTime to)
    {
    var inRange = _repo.GetAppointments()
    .Where(a => a.Date >= from && a.Date <= to)
    .ToList();
    return (inRange.Count, inRange.Sum(a => a.Cost));
    }
}
public static class Program
{
    public static void Main()
    {
    var repo = new ClinicRepository("Host=localhost;Database=clinic;Username=student;Password=student");
    var reports = new ClinicReports(repo);
    reports.DoctorStats();
    Console.WriteLine();
    reports.TopDoctors(3);
    Console.WriteLine();
    reports.PatientVisits();
    Console.WriteLine();
    var (count, total) = reports.Period(new DateTime(2025, 3, 1), new DateTime(2025, 3, 31));
    Console.WriteLine($"Березень 2025: {count} прийомів, {total:F2} грн");
    }
}