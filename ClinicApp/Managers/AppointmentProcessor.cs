using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentProcessor
{
    private readonly List<Action<Appointment>> _actions = new();

    // Додає просту дію
    public AppointmentProcessor Run(Action<Appointment> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        _actions.Add(action);

        return this;
    }

    // Умовна дія: це теж одна дія, побудована з двох частин
    public AppointmentProcessor RunIf(
        Func<Appointment, bool> condition,
        Action<Appointment> action)
    {
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentNullException.ThrowIfNull(action);

        _actions.Add(appointment =>
        {
            if (condition(appointment))
                action(appointment);
        });

        return this;
    }

    // Поєднання двох дій теж одна дія
    public AppointmentProcessor Combine(
        Action<Appointment> first,
        Action<Appointment> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        _actions.Add(appointment =>
        {
            first(appointment);
            second(appointment);
        });

        return this;
    }

    public AppointmentProcessor Clear()
    {
        _actions.Clear();

        return this;
    }

    // Виконує всі накопичені дії над кожним записом.
    // Повертає, скільки записів оброблено (0, якщо дій ще немає)
    public int Process(IEnumerable<Appointment> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        if (_actions.Count == 0)
            return 0;

        int processed = 0;

        foreach (Appointment appointment in items)
        {
            foreach (Action<Appointment> action in _actions)
            {
                action(appointment);
            }

            processed++;
        }

        return processed;
    }
}