using ClinicApp.Enums;

namespace ClinicApp.Models;

public class SpecialityReport
{
    public Speciality Speciality { get; }
    public int DoctorCount { get; }
    public int AppointmentCount { get; }
    public decimal TotalRevenue { get; }

    public SpecialityReport(
        Speciality speciality,
        int doctorCount,
        int appointmentCount,
        decimal totalRevenue)
    {
        Speciality = speciality;
        DoctorCount = doctorCount;
        AppointmentCount = appointmentCount;
        TotalRevenue = totalRevenue;
    }

    public override string ToString()
    {
        return $"{Speciality} | лікарів: {DoctorCount} | " +
               $"прийомів: {AppointmentCount} | виручка: {TotalRevenue:N2} грн";
    }
}