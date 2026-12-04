using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions;

public static class DoctorExtensions
{
    public static IEnumerable<Doctor> BySpeciality(
        this IEnumerable<Doctor> source,
        Speciality speciality)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(d => d.Speciality == speciality);
    }

    // Лікарі, які працюють у вказану годину
    public static IEnumerable<Doctor> WorkingAt(
        this IEnumerable<Doctor> source,
        int hour)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(d => d.WorkSchedule.Contains(hour));
    }

    public static IEnumerable<Doctor> WithAppointments(
        this IEnumerable<Doctor> source,
        IEnumerable<Appointment> appointments)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(appointments);

        HashSet<int> doctorIds = appointments
            .Select(a => a.DoctorId)
            .ToHashSet();

        return source.Where(d => doctorIds.Contains(d.Id));
    }
}