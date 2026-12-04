using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions;

public static class PatientExtensions
{
    public static IEnumerable<Patient> WithBloodType(
        this IEnumerable<Patient> source,
        BloodType bloodType)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(p => p.BloodType == bloodType);
    }

    public static IEnumerable<Patient> Adults(this IEnumerable<Patient> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(p => p.IsAdult);
    }

    // Умова залежить від іншої колекції, тому її передають параметром
    public static IEnumerable<Patient> WithAppointments(
        this IEnumerable<Patient> source,
        IEnumerable<Appointment> appointments)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(appointments);

        HashSet<int> patientIds = appointments
            .Select(a => a.PatientId)
            .ToHashSet();

        return source.Where(p => patientIds.Contains(p.Id));
    }
}