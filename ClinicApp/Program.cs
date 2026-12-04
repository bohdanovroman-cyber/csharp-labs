using ClinicApp.Models;
using ClinicApp.Enums;
using ClinicApp.Interfaces;
using ClinicApp.Managers;
using ClinicApp;
using System.Globalization;
using ClinicApp.Comparators;
using ClinicApp.Events;
using ClinicApp.Extensions;

// ===== Налаштування =====

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ===== Створення клініки =====

Clinic clinic = new Clinic("Медична Клініка");
clinic.Appointments.AppointmentBooked += OnAppointmentBookedConsole;

// ===== Додавання пацієнтів =====

clinic.Patients.Add(new Patient(
    "Олександр",
    "Коваленко",
    new DateTime(1990, 5, 14),
    BloodType.APositive,
    "0971112233",
    "kovalenko@gmail.com"));

clinic.Patients.Add(new Patient(
    "Марія",
    "Шевченко",
    new DateTime(2003, 11, 28),
    BloodType.ONegative,
    "0504445566",
    "m.shevchenko@gmail.com"));

clinic.Patients.Add(new Patient(
    "Іван",
    "Бондаренко",
    new DateTime(1978, 3, 2),
    BloodType.BPositive,
    "0637778899",
    "i.bond@gmail.com"));

// ===== Додавання лікарів =====

clinic.Doctors.Add(new Doctor(
    "Андрій",
    "Мельник",
    Speciality.Cardiology,
    "LIC-1001",
    "0671110001",
    new WorkSchedule(8, 16)));

clinic.Doctors.Add(new Doctor(
    "Олена",
    "Ткаченко",
    Speciality.General,
    "LIC-1002",
    "0671110002",
    new WorkSchedule(9, 17)));

clinic.Doctors.Add(new Doctor(
    "Сергій",
    "Кравченко",
    Speciality.Surgery,
    "LIC-1003",
    "0671110003",
    new WorkSchedule(10, 18)));

// ===== Task4: Завантаження збереженої сесії =====

if (clinic.Session.Exists())
{
    Console.Write("Завантажити сесію? (y/n): ");
    string loadAnswer = Console.ReadLine() ?? "";

    if (loadAnswer.Equals("y", StringComparison.OrdinalIgnoreCase))
    {
        clinic.Session.LoadPatients(clinic);
    }
}

// ===== Створення прийомів різних типів =====

clinic.Appointments.Book(
    1, 1, DateTime.Now.AddDays(1).AddHours(2), 30);

clinic.Appointments.BookUrgent(
    2, 2, DateTime.Now.AddDays(2).AddHours(4),
    "Гострий біль", 45);

clinic.Appointments.BookSpecialist(
    3, 3, DateTime.Now.AddDays(3).AddHours(1),
    "Цукровий діабет", 60);

// ===== Медичні записи =====

clinic.MedicalRecords.Add(new Diagnosis(
    1, 1, DateTime.Today.AddDays(-20),
    "I10", "Гіпертонічна хвороба", true));

clinic.MedicalRecords.Add(new LabResult(
    1, 1, DateTime.Today.AddDays(-18),
    "Гемоглобін", 145, "г/л", "120–160", true));

clinic.MedicalRecords.Add(new Prescription(
    1, 1, DateTime.Today.AddDays(-5),
    "Лізиноприл", "10 мг", 30,
    "1 раз на добу вранці"));

clinic.MedicalRecords.Add(new Prescription(
    1, 2, DateTime.Today.AddDays(-60),
    "Ібупрофен", "200 мг", 7,
    "після їжі"));

clinic.MedicalRecords.Add(new Diagnosis(
    2, 2, DateTime.Today.AddDays(-10),
    "J06.9", "Гостра інфекція дихальних шляхів"));

clinic.MedicalRecords.Add(new LabResult(
    2, 2, DateTime.Today.AddDays(-9),
    "Глюкоза", 6.9, "ммоль/л", "3.9–5.6", false));

clinic.MedicalRecords.Add(new Prescription(
    2, 2, DateTime.Today.AddDays(-3),
    "Амоксицилін", "500 мг", 7,
    "3 рази на добу"));

clinic.MedicalRecords.Add(new Diagnosis(
    3, 3, DateTime.Today.AddDays(-30),
    "E11", "Цукровий діабет 2 типу", true));

clinic.MedicalRecords.Add(new Prescription(
    3, 3, DateTime.Today.AddDays(-20),
    "Метформін", "850 мг", 90,
    "2 рази на добу під час їжі"));

// ===== Демонстрація override проти new =====

Appointment demo = clinic.Appointments.GetAll()[1];

Console.WriteLine("\n=== override проти new ===");

Console.WriteLine(
    $"Через змінну Appointment, GetDescription(): {demo.GetDescription()}");

Console.WriteLine(
    $"Через змінну Appointment, GetPriority(): {demo.GetPriority()}");

UrgentAppointment urgentDemo = (UrgentAppointment)demo;

Console.WriteLine(
    $"Через змінну UrgentAppointment, GetPriority(): {urgentDemo.GetPriority()}");

ShowMainMenu(clinic);


// =====================================================
// ОБРОБНИК ПОДІЇ AppointmentBooked
// =====================================================

static void OnAppointmentBookedConsole(object? sender, AppointmentEventArgs e)
{
    Console.WriteLine(
        $"[EVENT] Запис #{e.AppointmentId} створено: пацієнт #{e.PatientId}, " +
        $"лікар #{e.DoctorId}, {e.ScheduledAt:dd.MM.yyyy HH:mm}");
}


// =====================================================
// ГОЛОВНЕ МЕНЮ
// =====================================================

static void ShowMainMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ КЛІНІКИ ===");
        Console.WriteLine("1. Управління пацієнтами – картотека пацієнтів");
        Console.WriteLine("2. Управління лікарями – лікарі та їхні графіки");
        Console.WriteLine("3. Управління записами – запис, скасування, перегляд");
        Console.WriteLine("4. Медична картка – діагнози, аналізи, рецепти");
        Console.WriteLine("5. Рахунки – оплата та борги за прийоми");
        Console.WriteLine("6. Черга – очікування, прийом");
        Console.WriteLine("7. Звіт клініки – загальна статистика");
        Console.WriteLine("8. Аналітика – рейтинги лікарів і пацієнтів");
        Console.WriteLine("9. Плани лікування — рефлексія, атрибути");
        Console.WriteLine("10. Всі записи на сьогодні – розклад на сьогодні");
        Console.WriteLine("11. Звіти – групування, топи, виручка");
        Console.WriteLine("12. Фільтри — Func, Action, Pipeline");
        Console.WriteLine("13. Файли");
        Console.WriteLine("0. Вихід з програми");
        Console.Write("Оберіть розділ: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                ShowPatientMenu(clinic);
                break;

            case "2":
                ShowDoctorMenu(clinic);
                break;

            case "3":
                ShowAppointmentMenu(clinic);
                break;

            case "4":
                ShowMedicalMenu(clinic);
                break;

            case "5":
                ShowBillingMenu(clinic);
                break;

            case "6":
                WaitingRoomMenu(clinic);
                break;

            case "7":
                clinic.GenerateReport();
                break;

            case "8":
                AnalyticsMenu(clinic);
                break;

            case "9":
                TreatmentPlansMenu(clinic);
                break;

            case "10":
                clinic.DisplaySchedule(DateTime.Today);
                break;

            case "11":
                ReportsMenu(clinic);
                break;

            case "12":
                FunctionalMenu(clinic);
                break;

            case "13":
                FilesMenu(clinic);
                break;

            // ===== Task4: Збереження сесії при виході =====
            case "0":
                clinic.Tracker.PrintSummary();
                clinic.Tracker.SaveSummary();

                Console.Write("Зберегти сесію? (y/n): ");
                string saveAnswer = Console.ReadLine() ?? "";

                if (saveAnswer.Equals("y", StringComparison.OrdinalIgnoreCase))
                {
                    clinic.Session.SavePatients(clinic);
                }

                Console.WriteLine("Завершення роботи програми...");
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// ЧЕРГА ОЧІКУВАННЯ
// =====================================================

static void WaitingRoomMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Черга очікування ---");
        Console.WriteLine("1. Додати пацієнта в чергу");
        Console.WriteLine("2. Прийняти першого");
        Console.WriteLine("3. Хто перший?");
        Console.WriteLine("4. Скільки в черзі");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                try
                {
                    Console.Write("Введіть ID пацієнта: ");
                    int id = int.Parse(Console.ReadLine()!);

                    Patient? patient = clinic.Patients.FindById(id);

                    if (patient == null)
                    {
                        Console.WriteLine($"Пацієнта з ID {id} не знайдено.");
                        break;
                    }

                    clinic.WaitingRoom.Enqueue(patient);
                    Console.WriteLine($"{patient.FullName} додано в чергу.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: ID має бути числом!");
                }
                break;

            case "2":
                try
                {
                    Patient next = clinic.WaitingRoom.Dequeue();
                    Console.WriteLine($"Приймаємо: {next.FullName}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;

            case "3":
                try
                {
                    Patient first = clinic.WaitingRoom.Peek();
                    Console.WriteLine($"Перший у черзі: {first.FullName}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                break;

            case "4":
                Console.WriteLine($"У черзі: {clinic.WaitingRoom.Count}");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// АНАЛІТИКА
// =====================================================

static List<DoctorStats> CollectDoctorStats(Clinic clinic)
{
    List<DoctorStats> result = new();

    foreach (DoctorStats stats in clinic.Analytics.ComputeDoctorStats())
    {
        result.Add(stats);
    }

    return result;
}

static List<PatientStats> CollectPatientStats(Clinic clinic)
{
    List<PatientStats> result = new();

    foreach (PatientStats stats in clinic.Analytics.ComputePatientStats())
    {
        result.Add(stats);
    }

    return result;
}

static void AnalyticsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Аналітика ---");
        Console.WriteLine("1. Лікарі за навантаженням");
        Console.WriteLine("2. Лікарі за виручкою");
        Console.WriteLine("3. Лікарі за алфавітом");
        Console.WriteLine("4. Пацієнти за активністю");
        Console.WriteLine("5. Пацієнти за витраченою сумою");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть звіт: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
            case "2":
            case "3":
                List<DoctorStats> doctorStats = CollectDoctorStats(clinic);

                if (doctorStats.Count == 0)
                {
                    Console.WriteLine("Лікарів ще немає.");
                    break;
                }

                if (choice == "1")
                {
                    doctorStats.Sort();
                    Console.WriteLine("\n=== Лікарі за навантаженням ===");
                }
                else if (choice == "2")
                {
                    doctorStats.Sort(new DoctorByRevenueComparer());
                    Console.WriteLine("\n=== Лікарі за виручкою ===");
                }
                else
                {
                    doctorStats.Sort(new DoctorByNameComparer());
                    Console.WriteLine("\n=== Лікарі за алфавітом ===");
                }

                foreach (DoctorStats item in doctorStats)
                {
                    Console.WriteLine(item);
                }
                break;

            case "4":
            case "5":
                List<PatientStats> patientStats = CollectPatientStats(clinic);

                if (patientStats.Count == 0)
                {
                    Console.WriteLine("Пацієнтів ще немає.");
                    break;
                }

                if (choice == "4")
                {
                    patientStats.Sort();
                    Console.WriteLine("\n=== Пацієнти за активністю ===");
                }
                else
                {
                    patientStats.Sort(new PatientBySpentComparer());
                    Console.WriteLine("\n=== Пацієнти за витраченою сумою ===");
                }

                foreach (PatientStats item in patientStats)
                {
                    Console.WriteLine(item);
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ ПАЦІЄНТІВ
// =====================================================

static void ShowPatientMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Управління пацієнтами ---");
        Console.WriteLine("1. Показати всіх пацієнтів");
        Console.WriteLine("2. Додати нового пацієнта");
        Console.WriteLine("3. Знайти пацієнта за ID");
        Console.WriteLine("4. Знайти пацієнта за ім'ям / прізвищем");
        Console.WriteLine("5. Видалити пацієнта за ID");
        Console.WriteLine("6. Переглянути статистику пацієнтів");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                clinic.Patients.DisplayAll();
                break;

            case "2":
                try
                {
                    Console.Write("Введіть ім'я: ");
                    string firstName = Console.ReadLine()!;

                    Console.Write("Введіть прізвище: ");
                    string lastName = Console.ReadLine()!;

                    Console.Write("Введіть дату народження (РРРР-ММ-ДД): ");
                    DateTime birthDate = DateTime.Parse(Console.ReadLine()!);

                    Console.WriteLine("Оберіть групу крові:");
                    Console.WriteLine("0 - Unknown, 1 - APositive, 2 - ANegative, 3 - BPositive, 4 - BNegative, 5 - ABPositive, 6 - ABNegative, 7 - OPositive, 8 - ONegative");
                    Console.Write("Введіть номер групи крові (0-8): ");

                    int bloodChoice = int.Parse(Console.ReadLine()!);
                    BloodType bloodType = (BloodType)bloodChoice;

                    Console.Write("Введіть номер телефону: ");
                    string phone = Console.ReadLine()!;

                    Console.Write("Введіть email: ");
                    string email = Console.ReadLine()!;

                    Patient newPatient = new Patient(
                        firstName,
                        lastName,
                        birthDate,
                        bloodType,
                        phone,
                        email);

                    clinic.Patients.Add(newPatient);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine(
                        "[Помилка формату]: Введено некоректне число або дату!");
                }
                break;

            case "3":
                try
                {
                    Console.Write("Введіть ID пацієнта: ");
                    int id = int.Parse(Console.ReadLine()!);

                    Patient? p = clinic.Patients.FindById(id);

                    if (p != null)
                        Console.WriteLine($"Знайдено: {p}");
                    else
                        Console.WriteLine($"Пацієнта з ID {id} не знайдено.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: ID має бути числом!");
                }
                break;

            case "4":
                Console.Write("Введіть ім'я або прізвище для пошуку: ");
                string name = Console.ReadLine()!;

                Patient[] found = clinic.Patients.FindByName(name);

                if (found.Length == 0)
                {
                    Console.WriteLine("Пацієнтів не знайдено.");
                }
                else
                {
                    Console.WriteLine($"\nЗнайдено пацієнтів: {found.Length}");

                    for (int i = 0; i < found.Length; i++)
                    {
                        Console.WriteLine(found[i]);
                    }
                }
                break;

            case "5":
                try
                {
                    Console.Write("Введіть ID пацієнта для видалення: ");
                    int removeId = int.Parse(Console.ReadLine()!);

                    if (clinic.Patients.RemoveById(removeId))
                    {
                        Console.WriteLine(
                            $"Пацієнта з ID {removeId} успішно видалено.");
                    }
                    else
                    {
                        Console.WriteLine(
                            $"Не вдалося видалити: пацієнта з ID {removeId} не знайдено.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: ID має бути числом!");
                }
                break;

            case "6":
                clinic.Patients.DisplayStats();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ ЛІКАРІВ
// =====================================================

static void ShowDoctorMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Управління лікарями ---");
        Console.WriteLine("1. Показати всіх лікарів");
        Console.WriteLine("2. Додати нового лікаря");
        Console.WriteLine("3. Знайти лікаря за ID");
        Console.WriteLine("4. Знайти лікарів за спеціальністю");
        Console.WriteLine("5. Вільні години лікаря");
        Console.WriteLine("6. Видалити лікаря за ID");
        Console.WriteLine("7. Переглянути статистику лікарів");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                clinic.Doctors.DisplayAll();
                break;

            case "2":
                try
                {
                    Console.Write("Введіть ім'я: ");
                    string firstName = Console.ReadLine()!;

                    Console.Write("Введіть прізвище: ");
                    string lastName = Console.ReadLine()!;

                    Console.WriteLine("Оберіть спеціальність:");
                    Console.WriteLine("0 - General, 1 - Cardiology, 2 - Neurology, 3 - Pediatrics, 4 - Surgery, 5 - Orthopedics, 6 - Dermatology, 7 - Emergency");
                    Console.Write("Введіть номер спеціальності (0-7): ");

                    int specChoice = int.Parse(Console.ReadLine()!);
                    Speciality speciality = (Speciality)specChoice;

                    Console.Write("Введіть номер ліцензії: ");
                    string licenseNumber = Console.ReadLine()!;

                    Console.Write("Введіть номер телефону: ");
                    string phone = Console.ReadLine()!;

                    Console.Write("Початок робочого дня (година, за замовчуванням 8): ");
                    string startInput = Console.ReadLine()!;

                    int startHour = string.IsNullOrWhiteSpace(startInput)
                        ? 8
                        : int.Parse(startInput);

                    Console.Write("Кінець робочого дня (година, за замовчуванням 17): ");
                    string endInput = Console.ReadLine()!;

                    int endHour = string.IsNullOrWhiteSpace(endInput)
                        ? 17
                        : int.Parse(endInput);

                    WorkSchedule schedule = new WorkSchedule(startHour, endHour);

                    Doctor newDoctor = new Doctor(
                        firstName,
                        lastName,
                        speciality,
                        licenseNumber,
                        phone,
                        schedule);

                    clinic.Doctors.Add(newDoctor);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: Введено некоректне число!");
                }
                break;

            case "3":
                try
                {
                    Console.Write("Введіть ID лікаря: ");
                    int id = int.Parse(Console.ReadLine()!);

                    Doctor? doc = clinic.Doctors.FindById(id);

                    if (doc != null)
                        Console.WriteLine($"Знайдено: {doc}");
                    else
                        Console.WriteLine($"Лікаря з ID {id} не знайдено.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: ID має бути числом!");
                }
                break;

            case "4":
                Console.Write(
                    "Введіть спеціальність (General, Cardiology, Surgery...): ");

                string inputSpec = Console.ReadLine()!;

                if (Enum.TryParse<Speciality>(
                    inputSpec,
                    true,
                    out Speciality searchSpec))
                {
                    Doctor[] found = clinic.Doctors.FindBySpeciality(searchSpec);

                    if (found.Length == 0)
                    {
                        Console.WriteLine(
                            "Лікарів за цією спеціальністю не знайдено.");
                    }
                    else
                    {
                        Console.WriteLine($"\nЗнайдено лікарів: {found.Length}");

                        for (int i = 0; i < found.Length; i++)
                        {
                            Console.WriteLine(found[i]);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Такої спеціальності не існує.");
                }
                break;

            case "5":
                try
                {
                    Console.Write("Введіть ID лікаря: ");
                    int freeDocId = int.Parse(Console.ReadLine()!);

                    Doctor? freeDoc = clinic.Doctors.FindById(freeDocId);

                    if (freeDoc == null)
                    {
                        Console.WriteLine(
                            $"Лікаря з ID {freeDocId} не знайдено.");
                        break;
                    }

                    ISchedulable schedulable = freeDoc;

                    Console.Write("Введіть дату (РРРР-ММ-ДД): ");
                    DateTime slotDate = DateTime.Parse(Console.ReadLine()!);

                    Console.Write("Скільки слотів показати: ");
                    int slotCount = int.Parse(Console.ReadLine()!);

                    DateTime[] slots = schedulable.GetAvailableSlots(
                        slotDate,
                        slotCount);

                    Console.WriteLine(
                        $"\nВільні години лікаря {freeDoc.FullName}:");

                    for (int i = 0; i < slots.Length; i++)
                    {
                        Console.WriteLine(slots[i].ToString("HH:mm"));
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"[Помилка]: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine(
                        "[Помилка формату]: Введено некоректне число або дату!");
                }
                break;

            case "6":
                try
                {
                    Console.Write("Введіть ID лікаря для видалення: ");
                    int removeId = int.Parse(Console.ReadLine()!);

                    if (clinic.Doctors.Remove(removeId))
                    {
                        Console.WriteLine(
                            $"Лікаря з ID {removeId} успішно видалено.");
                    }
                    else
                    {
                        Console.WriteLine(
                            $"Не вдалося видалити: лікаря з ID {removeId} не знайдено.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("[Помилка формату]: ID має бути числом!");
                }
                break;

            case "7":
                clinic.Doctors.DisplayStats();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ ЗАПИСІВ
// =====================================================

static void ShowAppointmentMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Управління записами на прийом ---");
        Console.WriteLine("1. Показати всі записи");
        Console.WriteLine("2. Переглянути записи за типом прийому");
        Console.WriteLine("10. Надати VIP-знижку на запис");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                clinic.Appointments.DisplayList(
                    clinic.Appointments.GetAll());
                break;

            case "2":
                ShowAppointmentsByTypeMenu(clinic);
                break;

            case "10":
                try
                {
                    Console.Write("Введіть ID запису: ");
                    int vipId = int.Parse(Console.ReadLine()!);

                    clinic.Appointments.ApplyVip(vipId);
                }
                catch (FormatException)
                {
                    Console.WriteLine(
                        "[Помилка формату]: ID має бути числом!");
                }
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// ФІЛЬТРАЦІЯ ЗАПИСІВ ЗА ТИПОМ ПРИЙОМУ
// =====================================================

static void ShowAppointmentsByTypeMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Записи за типом прийому ---");
        Console.WriteLine("1. Термінові");
        Console.WriteLine("2. Консультації спеціалістів");
        Console.WriteLine("3. Звичайні");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                Console.WriteLine("\n=== Термінові прийоми ===");
                clinic.Appointments.DisplayList(
                    clinic.Appointments.GetUrgent());
                break;

            case "2":
                Console.WriteLine("\n=== Консультації спеціалістів ===");
                clinic.Appointments.DisplayList(
                    clinic.Appointments.GetSpecialist());
                break;

            case "3":
                Console.WriteLine("\n=== Звичайні прийоми ===");
                clinic.Appointments.DisplayList(
                    clinic.Appointments.GetRegular());
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ МЕДИЧНОЇ КАРТКИ
// =====================================================

static void ShowMedicalMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Медична картка ---");
        Console.WriteLine("1. Перегляд медичних записів");
        Console.WriteLine("0. Повернутися в головне меню");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                Console.WriteLine(
                    "Для перегляду медичних записів використовуйте відповідні методи MedicalRecords.");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ РАХУНКІВ
// =====================================================

static void ShowBillingMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n──────────────── Рахунки ──────────────────");
        Console.WriteLine("1. Борги пацієнта");
        Console.WriteLine("2. Всі неоплачені записи");
        Console.WriteLine("3. Оплатити запис");
        Console.WriteLine("4. Загальний борг клініки");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть дію: ");

        string choice = Console.ReadLine()!;

        switch (choice)
        {
            case "1":
                Console.Write("Введіть ID пацієнта: ");

                if (int.TryParse(Console.ReadLine(), out int patientId))
                {
                    IPayable[] unpaid =
                        clinic.Billing.GetUnpaidByPatient(patientId);

                    Console.WriteLine(
                        $"\nНеоплачені записи пацієнта #{patientId}:");

                    clinic.Billing.DisplayUnpaid(unpaid);

                    Console.WriteLine(
                        $"Борг: {clinic.Billing.GetPatientDebt(patientId):F2} грн");
                }
                else
                {
                    Console.WriteLine(
                        "[Помилка формату]: ID має бути числом!");
                }
                break;

            case "2":
                clinic.Billing.DisplayUnpaid(
                    clinic.Billing.GetAllUnpaid());
                break;

            case "3":
                Console.Write("Введіть ID запису для оплати: ");

                if (int.TryParse(Console.ReadLine(), out int appId))
                {
                    if (clinic.Billing.PayAppointment(appId))
                    {
                        Console.WriteLine($"Запис [{appId}] оплачено.");
                    }
                    else
                    {
                        Console.WriteLine(
                            "Не вдалося оплатити: запис не знайдено, вже оплачений або скасований.");
                    }
                }
                else
                {
                    Console.WriteLine(
                        "[Помилка формату]: ID має бути числом!");
                }
                break;

            case "4":
                Console.WriteLine(
                    $"Загальний борг клініки: {clinic.Billing.GetTotalDebt():F2} грн");
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ ЗВІТІВ
// =====================================================

static bool ReadPositive(string prompt, out int value)
{
    Console.Write(prompt);

    if (int.TryParse(Console.ReadLine(), out value) && value > 0)
        return true;

    Console.WriteLine("[Помилка формату]: введіть додатне ціле число.");
    return false;
}

static string StatusName(AppointmentStatus status)
{
    return status switch
    {
        AppointmentStatus.Scheduled => "Заплановано",
        AppointmentStatus.Cancelled => "Скасовано",
        AppointmentStatus.Completed => "Завершено",
        _ => status.ToString()
    };
}

static void ReportsMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Звіти ---");
        Console.WriteLine("1. Звіт за спеціальностями");
        Console.WriteLine("2. Топ лікарів за виручкою");
        Console.WriteLine("3. Виручка по місяцях");
        Console.WriteLine("4. Пацієнти без записів");
        Console.WriteLine("5. Топ пацієнтів за витратами");
        Console.WriteLine("6. Записи за статусами");
        Console.WriteLine("7. Найзавантаженіші дні");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть звіт: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
            {
                List<SpecialityReport> reports = clinic.Reports.GetSpecialityReports();

                if (reports.Count == 0)
                {
                    Console.WriteLine("Даних немає: у клініці ще не додано жодного лікаря.");
                    break;
                }

                Console.WriteLine("\n=== Звіт за спеціальностями ===");

                foreach (SpecialityReport report in reports)
                    Console.WriteLine(report);

                break;
            }

            case "2":
            {
                if (!ReadPositive("Скільки лікарів показати: ", out int topDoctorsCount))
                    break;

                List<DoctorStats> top = clinic.Reports.GetTopDoctorsByRevenue(topDoctorsCount);

                if (top.Count == 0)
                {
                    Console.WriteLine("Даних немає: у клініці ще не додано жодного лікаря.");
                    break;
                }

                Console.WriteLine($"\n=== Топ-{topDoctorsCount} лікарів за виручкою ===");

                for (int i = 0; i < top.Count; i++)
                    Console.WriteLine($"{i + 1}. {top[i]}");

                break;
            }

            case "3":
            {
                if (!ReadPositive("Введіть рік (наприклад, 2026): ", out int year))
                    break;

                List<(int Month, decimal Revenue)> months = clinic.Reports.GetMonthlyRevenue(year);

                if (months.Count == 0)
                {
                    Console.WriteLine($"За {year} рік не було жодного оплачуваного запису.");
                    break;
                }

                string[] monthNames =
                {
                    "січень", "лютий", "березень", "квітень", "травень", "червень",
                    "липень", "серпень", "вересень", "жовтень", "листопад", "грудень"
                };

                Console.WriteLine($"\n=== Виручка по місяцях, {year} ===");

                foreach ((int Month, decimal Revenue) item in months)
                    Console.WriteLine($"{monthNames[item.Month - 1],-10} {item.Revenue:N2} грн");

                break;
            }

            case "4":
            {
                List<Patient> without = clinic.Reports.GetPatientsWithoutAppointments();

                if (without.Count == 0)
                {
                    Console.WriteLine("Усі пацієнти мають принаймні один запис (або пацієнтів ще немає).");
                    break;
                }

                Console.WriteLine($"\n=== Пацієнти без записів ({without.Count}) ===");

                foreach (Patient patient in without)
                    Console.WriteLine($"[{patient.Id}] {patient.FullName}");

                break;
            }

            case "5":
            {
                if (!ReadPositive("Скільки пацієнтів показати: ", out int topPatientsCount))
                    break;

                List<PatientStats> top = clinic.Reports.GetTopPatientsBySpent(topPatientsCount);

                if (top.Count == 0)
                {
                    Console.WriteLine("Даних немає: у клініці ще не додано жодного пацієнта.");
                    break;
                }

                Console.WriteLine($"\n=== Топ-{topPatientsCount} пацієнтів за витратами ===");

                for (int i = 0; i < top.Count; i++)
                    Console.WriteLine($"{i + 1}. {top[i]}");

                break;
            }

            case "6":
            {
                List<(AppointmentStatus Status, int Count)> statuses =
                    clinic.Reports.GetAppointmentsByStatus();

                if (statuses.Count == 0)
                {
                    Console.WriteLine("Даних немає: жодного запису ще не створено.");
                    break;
                }

                Console.WriteLine("\n=== Записи за статусами ===");

                foreach ((AppointmentStatus Status, int Count) item in statuses)
                    Console.WriteLine($"{StatusName(item.Status),-12} {item.Count}");

                break;
            }

            case "7":
            {
                if (!ReadPositive("Скільки днів показати: ", out int daysCount))
                    break;

                List<(DateTime Date, int Count)> days = clinic.Reports.GetBusiestDays(daysCount);

                if (days.Count == 0)
                {
                    Console.WriteLine("Даних немає: жодного активного запису ще не створено.");
                    break;
                }

                Console.WriteLine($"\n=== Топ-{daysCount} найзавантаженіших днів ===");

                foreach ((DateTime Date, int Count) item in days)
                    Console.WriteLine($"{item.Date:dd.MM.yyyy}  записів: {item.Count}");

                break;
            }

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ ФІЛЬТРІВ (Func, Action, Pipeline)
// =====================================================

static void FunctionalMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Фільтри: Func, Action, Pipeline ---");
        Console.WriteLine("1. Неоплачені майбутні прийоми (методи розширення)");
        Console.WriteLine("2. Прострочені прийоми");
        Console.WriteLine("3. Вартість неоплачених майбутніх прийомів");
        Console.WriteLine("4. Пацієнти за групою крові");
        Console.WriteLine("5. Лікарі, що працюють о вказаній годині");
        Console.WriteLine("6. Складені умови (AppointmentFilter)");
        Console.WriteLine("7. Набір дій над записами (AppointmentProcessor)");
        Console.WriteLine("8. Pipeline: записи дорожчі за поріг");
        Console.WriteLine("0. Назад");
        Console.Write("Оберіть пункт: ");

        string menuChoice = Console.ReadLine() ?? "";

        switch (menuChoice)
        {
            case "1":
            {
                Appointment[] result = clinic.Appointments.GetAll()
                    .Unpaid()
                    .Upcoming()
                    .ToArray();

                if (result.Length == 0)
                {
                    Console.WriteLine("Неоплачених майбутніх прийомів немає.");
                    break;
                }

                Console.WriteLine($"\n=== Неоплачені майбутні прийоми ({result.Length}) ===");
                clinic.Appointments.DisplayList(result);
                break;
            }

            case "2":
            {
                Appointment[] overdue = clinic.Appointments.GetAll()
                    .Overdue()
                    .ToArray();

                if (overdue.Length == 0)
                {
                    Console.WriteLine("Прострочених прийомів немає.");
                    break;
                }

                Console.WriteLine($"\n=== Прострочені прийоми ({overdue.Length}) ===");
                clinic.Appointments.DisplayList(overdue);
                break;
            }

            case "3":
            {
                decimal total = clinic.Appointments.GetAll()
                    .Unpaid()
                    .Upcoming()
                    .TotalCost();

                Console.WriteLine($"Вартість неоплачених майбутніх прийомів: {total:N2} грн");
                break;
            }

            case "4":
            {
                Console.WriteLine("0 - Unknown, 1 - APositive, 2 - ANegative, 3 - BPositive, 4 - BNegative, 5 - ABPositive, 6 - ABNegative, 7 - OPositive, 8 - ONegative");
                Console.Write("Введіть номер групи крові: ");

                if (!int.TryParse(Console.ReadLine(), out int bloodNumber)
                    || !Enum.IsDefined(typeof(BloodType), (BloodType)bloodNumber))
                {
                    Console.WriteLine("[Помилка формату]: введіть номер групи крові від 0 до 8.");
                    break;
                }

                BloodType bloodType = (BloodType)bloodNumber;

                Patient[] found = clinic.Patients.GetAll()
                    .WithBloodType(bloodType)
                    .ToArray();

                if (found.Length == 0)
                {
                    Console.WriteLine($"Пацієнтів з групою крові {bloodType} немає.");
                    break;
                }

                Console.WriteLine($"\n=== Пацієнти, група крові {bloodType} ({found.Length}) ===");

                foreach (Patient patient in found)
                    Console.WriteLine(patient);

                break;
            }

            case "5":
            {
                Console.Write("Введіть годину (0-23): ");

                if (!int.TryParse(Console.ReadLine(), out int hour) || hour < 0 || hour > 23)
                {
                    Console.WriteLine("[Помилка формату]: введіть ціле число від 0 до 23.");
                    break;
                }

                Doctor[] working = clinic.Doctors.GetAll()
                    .WorkingAt(hour)
                    .ToArray();

                if (working.Length == 0)
                {
                    Console.WriteLine($"О {hour}:00 жоден лікар не працює.");
                    break;
                }

                Console.WriteLine($"\n=== Лікарі, що працюють о {hour}:00 ({working.Length}) ===");

                foreach (Doctor doctor in working)
                {
                    Console.WriteLine(
                        $"[{doctor.Id}] {doctor.FullName} ({doctor.Speciality}) | {doctor.WorkSchedule.Display}");
                }

                break;
            }

            case "6":
            {
                Appointment[] source = clinic.Appointments.GetAll();

                // «Термінові і не оплачені і не скасовані»
                AppointmentFilter urgentUnpaid = new AppointmentFilter()
                    .Add(a => a is UrgentAppointment)
                    .And(a => !a.IsPaid)
                    .And(a => !a.IsCancelled);

                Appointment[] urgentResult = urgentUnpaid.Apply(source).ToArray();

                Console.WriteLine("\n=== Термінові, не оплачені й не скасовані ===");

                if (urgentResult.Length == 0)
                    Console.WriteLine("Таких записів немає.");
                else
                    clinic.Appointments.DisplayList(urgentResult);

                // «Не (оплачені або скасовані)»: демонстрація Or і Negate
                AppointmentFilter active = new AppointmentFilter()
                    .Add(a => a.IsPaid)
                    .Or(a => a.IsCancelled)
                    .Negate();

                Console.WriteLine(
                    $"\nАктивних неоплачених записів (Or + Negate): {active.Apply(source).Count()}");

                break;
            }

            case "7":
            {
                Appointment[] source = clinic.Appointments.GetAll();

                if (source.Length == 0)
                {
                    Console.WriteLine("Записів ще немає, тож обробляти нічого.");
                    break;
                }

                decimal sum = 0m;
                int counted = 0;

                AppointmentProcessor processor = new AppointmentProcessor()
                    .Run(a => clinic.Appointments.DisplayAppointment(a))
                    .RunIf(a => a is UrgentAppointment, a => Console.WriteLine("   ^ терміновий прийом"))
                    .Combine(a => counted++, a => sum += a.GetCost());

                int processed = processor.Process(source);

                Console.WriteLine($"\nОброблено записів: {processed}");
                Console.WriteLine($"Підраховано: {counted}, сума: {sum:N2} грн");
                break;
            }

            case "8":
            {
                Console.Write("Введіть поріг вартості (грн): ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal threshold) || threshold < 0)
                {
                    Console.WriteLine("[Помилка формату]: введіть невід'ємне число, наприклад 300 або 450.50.");
                    break;
                }

                clinic.Pipeline.Reset();

                int handled = clinic.Pipeline
                    .Where(a => !a.IsCancelled)
                    .Where(a => a.GetCost() >= threshold)
                    .Do(a => clinic.Appointments.DisplayAppointment(a))
                    .DoIf(a => a is UrgentAppointment, a => Console.WriteLine("   ^ терміновий прийом"))
                    .Execute(clinic.Appointments.GetAll());

                if (handled == 0)
                    Console.WriteLine($"Записів дорожчих за {threshold:N2} грн немає.");
                else
                    Console.WriteLine($"\nОброблено записів: {handled}");

                break;
            }

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір! Спробуйте ще раз.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ ФАЙЛІВ
// =====================================================

static void FilesMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n=== Файли ===");
        Console.WriteLine("1. Останні рядки лога");
        Console.WriteLine("2. Очистити лог");
        Console.WriteLine("3. Експортувати всі звіти");
        Console.WriteLine("4. Імпорт пацієнтів з CSV");
        Console.WriteLine("0. Назад");
        Console.Write("Ваш вибір: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                Console.Write("Скільки останніх рядків показати? ");

                if (!int.TryParse(Console.ReadLine(), out int count)
                    || count <= 0)
                {
                    Console.WriteLine("Введіть правильне число.");
                    break;
                }

                string[] lines = clinic.Logger.GetLastLines(count);

                if (lines.Length == 0)
                {
                    Console.WriteLine("Лог порожній або файл не існує.");
                }
                else
                {
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }
                }
                break;

            case "2":
                clinic.Logger.Clear();
                Console.WriteLine("Лог очищено.");
                break;

            case "3":
                string[] paths = clinic.Exporter.ExportAll();

                Console.WriteLine("\nЗвіти створено:");

                foreach (string path in paths)
                {
                    Console.WriteLine(path);
                }
                break;

            case "4":
                Console.Write("Введіть шлях до CSV-файлу: ");
                string filePath = Console.ReadLine() ?? "";

                CsvImporter importer = new CsvImporter();
                ImportResult importResult =
                    importer.ImportPatients(clinic, filePath);

                importResult.Display();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний пункт меню.");
                break;
        }
    }
}


// =====================================================
// МЕНЮ ПЛАНІВ ЛІКУВАННЯ
// =====================================================

static void TreatmentPlansMenu(Clinic clinic)
{
    while (true)
    {
        Console.WriteLine("\n--- Плани лікування ---");
        Console.WriteLine("1. Додати план (форма за атрибутами)");
        Console.WriteLine("2. Показати всі плани");
        Console.WriteLine("3. Перевірити невалідний план (демо валідатора)");
        Console.WriteLine("4. Змінити стан плану (Activate/Complete/Cancel)");
        Console.WriteLine("5. Інформація про тип TreatmentPlan (рефлексія)");
        Console.WriteLine("0. Назад");
        Console.Write("Вибір: ");

        switch (Console.ReadLine())
        {
            case "1":
                var plan = FormBuilder.Build<TreatmentPlan>();

                if (clinic.TreatmentPlans.Add(plan, out var vr))
                {
                    Console.WriteLine("План додано.");
                }
                else
                {
                    Console.WriteLine("План невалідний:");
                    Console.WriteLine(vr);
                }
                break;

            case "2":
                if (clinic.TreatmentPlans.Plans.Count == 0)
                {
                    Console.WriteLine("Планів немає.");
                }

                foreach (var p in clinic.TreatmentPlans.Plans)
                {
                    Console.WriteLine(p);
                }
                break;

            case "3":
                var bad = new TreatmentPlan
                {
                    Diagnosis = "",
                    Description = new string('x', 600),
                    DurationDays = 0,
                    Cost = -5
                };

                Console.WriteLine(ModelValidator.Validate(bad));
                break;

            case "4":
                Console.Write("Id плану: ");

                if (int.TryParse(Console.ReadLine(), out int id)
                    && clinic.TreatmentPlans.GetById(id) is { } tp)
                {
                    Console.Write("1-Activate 2-Complete 3-Cancel: ");

                    bool ok = Console.ReadLine() switch
                    {
                        "1" => tp.Activate(),
                        "2" => clinic.TreatmentPlans.Complete(tp.Id),
                        "3" => tp.Cancel(),
                        _ => false
                    };

                    Console.WriteLine(ok
                        ? $"Новий стан: {tp.Status}"
                        : "Перехід неможливий.");
                }
                else
                {
                    Console.WriteLine("План не знайдено.");
                }
                break;

            case "5":
                ModelValidator.PrintInfo(typeof(TreatmentPlan));
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Невірний вибір.");
                break;
        }
    }
}