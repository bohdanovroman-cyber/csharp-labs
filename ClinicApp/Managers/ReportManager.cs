using System.Linq;
using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Managers;

public class ReportManager
{
    private readonly AppointmentManager _appointments;
    private readonly DoctorManager _doctors;
    private readonly PatientManager _patients;

    public ReportManager(
        AppointmentManager appointments,
        DoctorManager doctors,
        PatientManager patients)
    {
        _appointments = appointments;
        _doctors = doctors;
        _patients = patients;
    }

    // У звітах рахуються лише не скасовані записи
    private Appointment[] GetActive()
    {
        return _appointments.GetAll()
            .Where(a => !a.IsCancelled)
            .ToArray();
    }

    private static DoctorStats BuildDoctorStats(Doctor doctor, Appointment[] active)
    {
        Appointment[] mine = active.Where(a => a.DoctorId == doctor.Id).ToArray();

        DateTime last = mine.Length == 0
            ? DateTime.MinValue
            : mine.Max(a => a.ScheduledAt);

        return new DoctorStats(
            doctor.Id, doctor.FullName, mine.Count(), mine.Sum(a => a.GetCost()), last);
    }

    private static PatientStats BuildPatientStats(Patient patient, Appointment[] active)
    {
        Appointment[] mine = active.Where(a => a.PatientId == patient.Id).ToArray();

        DateTime last = mine.Length == 0
            ? DateTime.MinValue
            : mine.Max(a => a.ScheduledAt);

        return new PatientStats(
            patient.Id, patient.FullName, mine.Count(), mine.Sum(a => a.GetCost()), last);
    }

    // 1. Групування лікарів за спеціальністю: лікарі, прийоми, виручка
    public List<SpecialityReport> GetSpecialityReports()
    {
        Appointment[] active = GetActive();

        return _doctors.GetAll()
            .GroupBy(d => d.Speciality)
            .Select(g => new SpecialityReport(
                g.Key,
                g.Count(),
                active.Count(a => g.Any(d => d.Id == a.DoctorId)),
                active.Where(a => g.Any(d => d.Id == a.DoctorId)).Sum(a => a.GetCost())))
            .OrderByDescending(r => r.TotalRevenue)
            .ThenBy(r => r.Speciality.ToString())
            .ToList();
    }

    // 2. Топ-N лікарів за виручкою
    public List<DoctorStats> GetTopDoctorsByRevenue(int n)
    {
        if (n <= 0)
            return new List<DoctorStats>();

        Appointment[] active = GetActive();

        return _doctors.GetAll()
            .Select(d => BuildDoctorStats(d, active))
            .OrderByDescending(s => s.TotalRevenue)
            .ThenBy(s => s.DoctorName)
            .Take(n)
            .ToList();
    }

    // 3. Виручка по місяцях вибраного року (лише місяці, де були записи)
    public List<(int Month, decimal Revenue)> GetMonthlyRevenue(int year)
    {
        return GetActive()
            .Where(a => a.ScheduledAt.Year == year)
            .GroupBy(a => a.ScheduledAt.Month)
            .Select(g => (Month: g.Key, Revenue: g.Sum(a => a.GetCost())))
            .OrderBy(x => x.Month)
            .ToList();
    }

    // 4. Пацієнти, у яких немає жодного запису
    public List<Patient> GetPatientsWithoutAppointments()
    {
        Appointment[] all = _appointments.GetAll();

        return _patients.GetAll()
            .Where(p => !all.Any(a => a.PatientId == p.Id))
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToList();
    }

    // 5. Топ-N пацієнтів за витраченою сумою
    public List<PatientStats> GetTopPatientsBySpent(int n)
    {
        if (n <= 0)
            return new List<PatientStats>();

        Appointment[] active = GetActive();

        return _patients.GetAll()
            .Select(p => BuildPatientStats(p, active))
            .OrderByDescending(s => s.TotalSpent)
            .ThenBy(s => s.PatientName)
            .Take(n)
            .ToList();
    }

    // 6. Кількість записів за статусами (враховує всі записи)
    public List<(AppointmentStatus Status, int Count)> GetAppointmentsByStatus()
    {
        return _appointments.GetAll()
            .GroupBy(a => a.Status)
            .Select(g => (Status: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Status)
            .ToList();
    }

    // 7. Топ-N найзавантаженіших днів
    public List<(DateTime Date, int Count)> GetBusiestDays(int n)
    {
        if (n <= 0)
            return new List<(DateTime Date, int Count)>();

        return GetActive()
            .GroupBy(a => a.ScheduledAt.Date)
            .Select(g => (Date: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Date)
            .Take(n)
            .ToList();
    }
}