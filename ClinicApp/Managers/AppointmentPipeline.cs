using ClinicApp.Models;

namespace ClinicApp.Managers;

// Фасад: «опиши умови -> опиши дії -> запусти»
public class AppointmentPipeline
{
    private readonly AppointmentFilter _filter;
    private readonly AppointmentProcessor _processor;

    public AppointmentPipeline()
    {
        _filter = new AppointmentFilter();
        _processor = new AppointmentProcessor();
    }

    // ===== Умови =====

    public AppointmentPipeline Where(Func<Appointment, bool> condition)
    {
        _filter.And(condition);

        return this;
    }

    public AppointmentPipeline OrWhere(Func<Appointment, bool> condition)
    {
        _filter.Or(condition);

        return this;
    }

    public AppointmentPipeline Not()
    {
        _filter.Negate();

        return this;
    }

    // ===== Дії =====

    public AppointmentPipeline Do(Action<Appointment> action)
    {
        _processor.Run(action);

        return this;
    }

    public AppointmentPipeline DoIf(
        Func<Appointment, bool> condition,
        Action<Appointment> action)
    {
        _processor.RunIf(condition, action);

        return this;
    }

    public AppointmentPipeline DoBoth(
        Action<Appointment> first,
        Action<Appointment> second)
    {
        _processor.Combine(first, second);

        return this;
    }

    // ===== Запуск =====

    // Результат фільтрації обчислюється один раз (ToArray), тому ліниве
    // перерахування не викликає умови двічі. Повертає, скільки оброблено
    public int Execute(IEnumerable<Appointment> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Appointment[] selected = _filter.Apply(source).ToArray();

        return _processor.Process(selected);
    }

    // Очищає і умови, і дії, щоб пайплайн можна було збирати заново
    public AppointmentPipeline Reset()
    {
        _filter.Clear();
        _processor.Clear();

        return this;
    }
}