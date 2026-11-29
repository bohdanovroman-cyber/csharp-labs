using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AnalyticsManager
{
    private readonly AppointmentManager _appointments;
    private readonly DoctorManager _doctors;
    private readonly PatientManager _patients;

    public AnalyticsManager(
        AppointmentManager appointments,
        DoctorManager doctors,
        PatientManager patients)
    {
        _appointments = appointments;
        _doctors = doctors;
        _patients = patients;
    }

    // Вкладений цикл став фільтрацією (Where) і агрегацією (Count, Sum, Max)
    public IEnumerable<DoctorStats> ComputeDoctorStats()
    {
        Appointment[] all = _appointments.GetAll();

        return _doctors.GetAll().Select(doctor =>
        {
            Appointment[] mine = all
                .Where(a => a.DoctorId == doctor.Id)
                .ToArray();

            // Max на порожній множині кидає виняток, тому лікар без прийомів
            // отримує DateTime.MinValue, як і раніше
            DateTime last = mine.Length == 0
                ? DateTime.MinValue
                : mine.Max(a => a.ScheduledAt);

            return new DoctorStats(
                doctor.Id,
                doctor.FullName,
                mine.Count(),
                mine.Sum(a => a.GetCost()),
                last);
        });
    }

    public IEnumerable<PatientStats> ComputePatientStats()
    {
        Appointment[] all = _appointments.GetAll();

        return _patients.GetAll().Select(patient =>
        {
            Appointment[] mine = all
                .Where(a => a.PatientId == patient.Id)
                .ToArray();

            DateTime last = mine.Length == 0
                ? DateTime.MinValue
                : mine.Max(a => a.ScheduledAt);

            return new PatientStats(
                patient.Id,
                patient.FullName,
                mine.Count(),
                mine.Sum(a => a.GetCost()),
                last);
        });
    }
}