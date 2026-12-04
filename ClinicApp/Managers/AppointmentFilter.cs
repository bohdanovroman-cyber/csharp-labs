using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentFilter
{
    // Єдине поле: поточний комбінований предикат.
    // null означає порожній фільтр, який пропускає все
    private Func<Appointment, bool>? _predicate;

    // Для порожнього фільтра поточна умова: «пропустити все»
    private Func<Appointment, bool> Current =>
        _predicate ?? (appointment => true);

    public AppointmentFilter Add(Func<Appointment, bool> condition)
    {
        return And(condition);
    }

    public AppointmentFilter And(Func<Appointment, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);

        // previous: окрема локальна змінна. Замикання бачить умову, яка була
        // до виклику, а не поле, яке за мить стане новою умовою
        Func<Appointment, bool> previous = Current;

        _predicate = appointment => previous(appointment) && condition(appointment);

        return this;
    }

    public AppointmentFilter Or(Func<Appointment, bool> condition)
    {
        ArgumentNullException.ThrowIfNull(condition);

        Func<Appointment, bool> previous = Current;

        _predicate = appointment => previous(appointment) || condition(appointment);

        return this;
    }

    public AppointmentFilter Negate()
    {
        Func<Appointment, bool> previous = Current;

        _predicate = appointment => !previous(appointment);

        return this;
    }

    public AppointmentFilter Clear()
    {
        _predicate = null;

        return this;
    }

    public bool Matches(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);

        return Current(appointment);
    }

    // Лінива фільтрація: порожній фільтр повертає колекцію без змін
    public IEnumerable<Appointment> Apply(IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Func<Appointment, bool>? snapshot = _predicate;

        return snapshot == null ? source : source.Where(snapshot);
    }
}