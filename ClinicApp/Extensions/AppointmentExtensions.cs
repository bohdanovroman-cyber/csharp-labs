using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions;

public static class AppointmentExtensions
{
    // Майбутні: заплановані й ще не наступили
    public static IEnumerable<Appointment> Upcoming(this IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(a => a.IsUpcoming);
    }

    // Прострочені: ще мають статус «заплановано», але час прийому вже минув
    public static IEnumerable<Appointment> Overdue(this IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        DateTime now = DateTime.Now;

        return source.Where(a =>
            a.Status == AppointmentStatus.Scheduled &&
            a.ScheduledAt < now);
    }

    // Неоплачені: не оплачені й не скасовані
    public static IEnumerable<Appointment> Unpaid(this IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(a => !a.IsPaid && !a.IsCancelled);
    }

    public static IEnumerable<Appointment> Urgent(this IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(a => a is UrgentAppointment);
    }

    public static IEnumerable<Appointment> ByDoctor(
        this IEnumerable<Appointment> source,
        int doctorId)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(a => a.DoctorId == doctorId);
    }

    public static IEnumerable<Appointment> ByPatient(
        this IEnumerable<Appointment> source,
        int patientId)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Where(a => a.PatientId == patientId);
    }

    // Сума одним викликом; на порожній колекції дає 0
    public static decimal TotalCost(this IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Sum(a => a.GetCost());
    }
}