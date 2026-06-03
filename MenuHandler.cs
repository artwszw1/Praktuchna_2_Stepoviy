using System.Text;
using Praktuchna_2_Stepoviy;

namespace Praktuchna_2_Stepoviy;

public class MenuHandler
{
    private StudentGroup _group;
    private const string SaveFile = "group_data_pr2.json";

    public MenuHandler(StudentGroup group) => _group = group;

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding  = Encoding.UTF8;

        while (true)
        {
            PrintHeader();
            PrintMenu();
            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":  AddStudent();              break;
                    case "2":  RemoveStudent();           break;
                    case "3":  ListStudentsWithLabs();    break;
                    case "4":  InitPortMatrix();          break;
                    case "5":  OpenClosePort();           break;
                    case "6":  WriteToPort();             break;
                    case "7":  ReadFromPort();            break;
                    case "8":  ShowMatrix();              break;
                    case "9":  AssignStudentToPort();     break;
                    case "10": SimulateLab();             break;
                    case "11": ShowLog();                 break;
                    case "12": SearchMenu();              break;
                    case "13": FileMenu();                break;
                    case "14": _group.PrintStatistics(); Pause(); break;
                    case "0":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("  До побачення!");
                        Console.ResetColor();
                        return;
                    default:
                        Warn("  Невідома команда.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Warn($"  Помилка: {ex.Message}");
                Pause();
            }
        }
    }

    // ── Хедер і меню ──────────────────────────────────────────────────────

    private void PrintHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.DarkCyan;
        var sb = new StringBuilder();
        sb.AppendLine("╔═══════════════════════════════════════════════════════════╗");
        sb.AppendLine("║    СИСТЕМА УПРАВЛІННЯ ГРУПОЮ + МАТРИЦЯ ПОРТІВ (ПР №2)     ║");
        sb.AppendLine($"║  Група: {_group.GroupName,-15} Курс:{_group.Course}  Студ:{_group.GroupSize,-4} Портів відкр:{_group.Matrix.CountOpenPorts(),-3}║");
        sb.AppendLine("╚═══════════════════════════════════════════════════════════╝");
        Console.Write(sb.ToString());
        Console.ResetColor();
    }

    private void PrintMenu()
    {
        Console.ForegroundColor = ConsoleColor.White;
        var sb = new StringBuilder();
        sb.AppendLine();
        sb.AppendLine("   1  — Додати студента");
        sb.AppendLine("   2  — Видалити студента");
        sb.AppendLine("   3  — Вивести студентів з оцінками лабораторних");
        sb.AppendLine("   4  — Ініціалізувати / перезавантажити матрицю портів");
        sb.AppendLine("   5  — Відкрити / закрити порт");
        sb.AppendLine("   6  — Записати дані в порт");
        sb.AppendLine("   7  — Прочитати дані з порту");
        sb.AppendLine("   8  — Повний стан матриці портів (16×16)");
        sb.AppendLine("   9  — Прив'язати студента до порту");
        sb.AppendLine("  10  — Симулювати лабораторну роботу студента");
        sb.AppendLine("  11  — Переглянути лог портів (StringBuilder)");
        sb.AppendLine("  12  — Пошук (студент / порт)");
        sb.AppendLine("  13  — Зберегти / Завантажити дані (JSON)");
        sb.AppendLine("  14  — Статистика групи");
        sb.AppendLine("   0  — Вийти");
        Console.Write(sb.ToString());
        Console.ResetColor();
        Console.Write("\n  Оберіть пункт: ");
    }

    // ── Пункти меню ───────────────────────────────────────────────────────

    private void AddStudent()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  ─── ДОДАТИ СТУДЕНТА ───");
        Console.ResetColor();

        string fullName    = ReadRequired("  ПІБ              : ");
        string recordBook  = ReadRequired("  Залікова (8 цифр): ");
        DateTime dob       = ReadDate    ("  Дата нар. (ДД.ММ.РРРР): ");
        string email       = ReadLine    ("  Email             : ");
        DateTime enroll    = ReadDate    ("  Дата зарах. (ДД.ММ.РРРР): ", DateTime.Today);
        double grade       = ReadDouble  ("  Початковий бал    : ", 0, 100);
        string notes       = ReadLine    ("  Нотатки           : ");

        var student = new Student(fullName, recordBook, dob, email, enroll) { Notes = notes };
        student.SetAverageGradeDirectly(grade);
        _group.AddStudent(student);
        Success($"  Студента '{fullName}' додано!");
        Pause();
    }

    private void RemoveStudent()
    {
        string rb = ReadRequired("  Номер залікової: ");
        var s = _group.FindStudent(rb);
        if (s == null) { Warn("  Не знайдено."); Pause(); return; }
        Console.WriteLine($"  Знайдено: {s.FullName}");
        Console.Write("  Підтвердити видалення (т/н)? ");
        if (Console.ReadLine()?.Trim().ToLower() == "т")
        { _group.RemoveStudent(rb); Success("  Видалено."); }
        else Console.WriteLine("  Скасовано.");
        Pause();
    }

    private void ListStudentsWithLabs()
    {
        var list = _group.GetAllStudents();
        if (list.Count == 0) { Warn("  Група порожня."); Pause(); return; }

        var sb = new StringBuilder();
        sb.AppendLine($"\n  {"№",-4} {"Залікова",-10} {"ПІБ",-28} {"Бал",6}  {"Сер.лаб",8}  Лабораторні");
        sb.AppendLine($"  {"─".PadRight(85, '─')}");
        for (int i = 0; i < list.Count; i++)
        {
            var s = list[i];
            byte[] labs = s.GetLabGrades();
            string labStr = string.Join(" ", Enumerable.Range(0, Student.LabCount).Select(j => $"{labs[j],3}"));
            sb.AppendLine($"  {i + 1,-4} {s.RecordBookNumber,-10} {s.FullName,-28} {s.AverageGrade,6:F2}  {s.GetAverageLabGrade(),8:F2}  {labStr}");
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(sb.ToString());
        Console.ResetColor();
        Pause();
    }

    private void InitPortMatrix()
    {
        Console.WriteLine("  Матриця вже ініціалізована при старті програми.");
        Console.WriteLine($"  Розмір: {PortMatrix.Rows}×{PortMatrix.Columns} = {PortMatrix.Rows * PortMatrix.Columns} портів.");
        Success("  Матриця готова до роботи.");
        Pause();
    }

    private void OpenClosePort()
    {
        int row = (int)ReadDouble("  Рядок [0–15]: ", 0, 15);
        int col = (int)ReadDouble("  Стовпець [0–15]: ", 0, 15);
        var port = _group.Matrix.GetPort(row, col);
        Console.WriteLine($"  Порт [{row},{col}] — {port.DeviceName} — {(port.IsOpen ? "ВІДКРИТ" : "ЗАКРИТ")}");
        Console.Write("  1 — Відкрити, 2 — Закрити: ");
        string opt = Console.ReadLine()?.Trim() ?? "";
        if (opt == "1") { _group.Matrix.OpenPort(row, col); _group.Logger.LogOperation("OPEN", row * 16 + col, $"[{row},{col}] {port.DeviceName}"); Success("  Відкрито."); }
        else if (opt == "2") { _group.Matrix.ClosePort(row, col); _group.Logger.LogOperation("CLOSE", row * 16 + col, $"[{row},{col}] {port.DeviceName}"); Success("  Закрито."); }
        else Warn("  Невірний вибір.");
        Pause();
    }

    private void WriteToPort()
    {
        int row = (int)ReadDouble("  Рядок [0–15]: ", 0, 15);
        int col = (int)ReadDouble("  Стовпець [0–15]: ", 0, 15);
        string text = ReadRequired("  Текст для запису: ");
        byte[] data = Encoding.UTF8.GetBytes(text);
        _group.Matrix.WriteToPort(row, col, data);
        int portNum = row * 16 + col;
        _group.Logger.LogOperation("WRITE", portNum, $"[{row},{col}] {data.Length} байт: \"{text.Substring(0, Math.Min(20, text.Length))}\"");
        Success($"  Записано {data.Length} байт у порт [{row},{col}].");
        Pause();
    }

    private void ReadFromPort()
    {
        int row = (int)ReadDouble("  Рядок [0–15]: ", 0, 15);
        int col = (int)ReadDouble("  Стовпець [0–15]: ", 0, 15);
        byte[] data = _group.Matrix.ReadFromPort(row, col);
        string text = Encoding.UTF8.GetString(data).TrimEnd('\0');
        int portNum = row * 16 + col;
        _group.Logger.LogOperation("READ", portNum, $"[{row},{col}] прочитано {data.Length} байт");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  Прочитано з порту [{row},{col}]: \"{text}\"");
        Console.ResetColor();
        Pause();
    }

    private void ShowMatrix()
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(_group.Matrix.GetMatrixView());
        Console.ResetColor();
        Pause();
    }

    private void AssignStudentToPort()
    {
        string rb = ReadRequired("  Залікова студента: ");
        var s = _group.FindStudent(rb);
        if (s == null) { Warn("  Студента не знайдено."); Pause(); return; }
        int row = (int)ReadDouble("  Рядок порту [0–15]: ", 0, 15);
        int col = (int)ReadDouble("  Стовп. порту [0–15]: ", 0, 15);
        _group.AssignStudentToPort(s, row, col);
        Success($"  Студент {s.FullName} → порт [{row},{col}].");
        Pause();
    }

    private void SimulateLab()
    {
        string rb = ReadRequired("  Залікова студента: ");
        var s = _group.FindStudent(rb);
        if (s == null) { Warn("  Студента не знайдено."); Pause(); return; }

        if (!s.HasPort)
        {
            Warn("  Студент не прив'язаний до порту. Спочатку оберіть пункт 9.");
            Pause();
            return;
        }

        int labNum   = (int)ReadDouble($"  Номер лабораторної [0–{Student.LabCount - 1}]: ", 0, Student.LabCount - 1);
        byte grade   = (byte)ReadDouble("  Оцінка [0–100]: ", 0, 100);
        _group.Matrix.OpenPort(s.AssignedRow!.Value, s.AssignedCol!.Value);
        _group.SimulateLabWork(s, labNum, grade);
        _group.Matrix.ClosePort(s.AssignedRow.Value, s.AssignedCol.Value);
        Success($"  Лабораторна №{labNum + 1} виконана, оцінка {grade}. Сер. лаб: {s.GetAverageLabGrade():F2}");
        Pause();
    }

    private void ShowLog()
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(_group.Logger.GetFullLog());
        Console.ResetColor();
        Console.Write("  Зберегти в файл? (т/н): ");
        if (Console.ReadLine()?.Trim().ToLower() == "т")
            _group.Logger.SaveLogToFile("port_log.txt");
        Pause();
    }

    private void SearchMenu()
    {
        Console.WriteLine("  1 — Студент за ПІБ");
        Console.WriteLine("  2 — Студент за заліковою");
        Console.WriteLine("  3 — Відкриті порти за ім'ям пристрою");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";

        if (opt == "1")
        {
            string q = ReadRequired("  Частина ПІБ: ");
            var res = _group.FindStudentByName(q);
            foreach (var s in res) Console.WriteLine($"  {s}");
            if (res.Count == 0) Warn("  Не знайдено.");
        }
        else if (opt == "2")
        {
            string rb = ReadRequired("  Залікова: ");
            var s = _group.FindStudent(rb);
            if (s != null) s.ShowDetailedInfo(); else Warn("  Не знайдено.");
        }
        else if (opt == "3")
        {
            string dev = ReadRequired("  Ім'я пристрою (частина): ");
            var ports = _group.Matrix.FindByDevice(dev);
            if (ports.Count == 0) { Warn("  Не знайдено відкритих портів."); }
            else { Console.ForegroundColor = ConsoleColor.Green; foreach (var p in ports) Console.WriteLine($"  {p}"); Console.ResetColor(); }
        }
        else Warn("  Невірний вибір.");
        Pause();
    }

    private void FileMenu()
    {
        Console.WriteLine("  1 — Зберегти, 2 — Завантажити");
        Console.Write("  Оберіть: ");
        string opt = Console.ReadLine()?.Trim() ?? "";
        Console.Write($"  Шлях [{SaveFile}]: ");
        string? path = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(path)) path = SaveFile;

        if (opt == "1") { _group.SaveToFile(path); Success($"  Збережено у '{path}'."); }
        else if (opt == "2") { _group.LoadFromFile(path); Success($"  Завантажено з '{path}'."); }
        else Warn("  Невірний вибір.");
        Pause();
    }

    // ── Допоміжні методи ───────────────────────────────────────────────────

    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? val = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(val)) return val;
            Warn("  Обов'язкове поле.");
        }
    }

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static DateTime ReadDate(string prompt, DateTime? def = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input) && def.HasValue) return def.Value;
            if (DateTime.TryParseExact(input, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dt))
                return dt;
            Warn("  Невірний формат. Введіть ДД.ММ.РРРР.");
        }
    }

    private static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine()?.Trim(),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double v)
                && v >= min && v <= max)
                return v;
            Warn($"  Введіть число від {min} до {max}.");
        }
    }

    private static void Success(string msg)
    { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(msg); Console.ResetColor(); }

    private static void Warn(string msg)
    { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine(msg); Console.ResetColor(); }

    private static void Pause()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("\n  Натисніть Enter для продовження...");
        Console.ResetColor();
        Console.ReadLine();
    }
}
