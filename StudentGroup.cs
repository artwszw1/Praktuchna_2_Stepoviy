using System.Text.Json;
using System.Text.Json.Serialization;

namespace Praktuchna_2_Stepoviy;

// DTO для серіалізації
internal class StudentDto2
{
    public string FullName          { get; set; } = string.Empty;
    public string RecordBookNumber  { get; set; } = string.Empty;
    public DateTime DateOfBirth     { get; set; }
    public string PersonalEmail     { get; set; } = string.Empty;
    public DateTime EnrollmentDate  { get; set; }
    public StudentStatus Status     { get; set; }
    public double AverageGrade      { get; set; }
    public string Notes             { get; set; } = string.Empty;
    public Dictionary<string, double> Grades { get; set; } = new();
    public byte[] LabGrades         { get; set; } = new byte[Student.LabCount];
    public int? AssignedRow         { get; set; }
    public int? AssignedCol         { get; set; }
}

internal class GroupDto2
{
    public string GroupName   { get; set; } = string.Empty;
    public string Specialty   { get; set; } = string.Empty;
    public int Course         { get; set; }
    public List<StudentDto2> Students { get; set; } = new();
}

/// <summary>
/// Група студентів — розширена: PortMatrix, PortLogger, методи для портів.
/// </summary>
public class StudentGroup
{
    private readonly List<Student> _students = new();

    public string GroupName  { get; set; }
    public string Specialty  { get; set; }
    public int    Course     { get; set; }

    public PortMatrix Matrix { get; } = new PortMatrix();
    public PortLogger Logger { get; } = new PortLogger();

    public int    GroupSize        => _students.Count;
    public double AverageGroupGrade =>
        _students.Count == 0 ? 0 : Math.Round(_students.Average(s => s.AverageGrade), 2);

    public StudentGroup(string groupName, string specialty, int course)
    {
        if (string.IsNullOrWhiteSpace(groupName))
            throw new ArgumentException("Назва групи не може бути порожньою.");
        if (course is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(course), "Курс від 1 до 6.");

        GroupName = groupName;
        Specialty = specialty;
        Course    = course;
    }

    // ── CRUD ──────────────────────────────────────────────────────────────

    public void AddStudent(Student s)
    {
        ArgumentNullException.ThrowIfNull(s);
        if (_students.Any(x => x.RecordBookNumber == s.RecordBookNumber))
            throw new InvalidOperationException(
                $"Студент з номером '{s.RecordBookNumber}' вже є в групі.");
        _students.Add(s);
    }

    public bool RemoveStudent(string recordBook)
    {
        var s = FindStudent(recordBook);
        if (s == null) return false;
        _students.Remove(s);
        return true;
    }

    public Student? FindStudent(string recordBook)
        => _students.FirstOrDefault(s => s.RecordBookNumber == recordBook);

    public List<Student> FindStudentByName(string namePart)
        => _students.Where(s => s.FullName.Contains(namePart, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Student> GetExcellentStudents()
        => _students.Where(s => s.IsExcellent()).OrderByDescending(s => s.AverageGrade).ToList();

    public List<Student> GetFailingStudents()
        => _students.Where(s => s.IsFailing()).OrderBy(s => s.AverageGrade).ToList();

    public List<Student> GetStudentsByStatus(StudentStatus status)
        => _students.Where(s => s.Status == status).ToList();

    public List<Student> GetAllStudents() => new(_students);

    // ── Порти ──────────────────────────────────────────────────────────────

    public void AssignStudentToPort(Student s, int row, int col)
    {
        if (s == null) throw new ArgumentNullException(nameof(s));
        s.AssignedRow = row;
        s.AssignedCol = col;
        Logger.LogOperation("ASSIGN", row * PortMatrix.Columns + col,
            $"Студент {s.FullName} → порт [{row},{col}]");
    }

    public List<Student> GetStudentsByPortStatus(bool isOpen)
    {
        return _students.Where(s =>
        {
            if (!s.HasPort) return false;
            var port = Matrix.GetPort(s.AssignedRow!.Value, s.AssignedCol!.Value);
            return port.IsOpen == isOpen;
        }).ToList();
    }

    /// <summary>Симулює виконання лабораторної: запис оцінки + дані в порт.</summary>
    public void SimulateLabWork(Student s, int labNumber, byte grade)
    {
        if (s == null) throw new ArgumentNullException(nameof(s));
        s.AddLabGrade(labNumber, grade);

        if (s.HasPort)
        {
            int row = s.AssignedRow!.Value, col = s.AssignedCol!.Value;
            var port = Matrix.GetPort(row, col);
            bool needOpen = !port.IsOpen;
            if (needOpen) port.Open();

            byte[] data = { (byte)labNumber, grade, 0xAB, 0xCD };
            port.Write(data);

            int portNum = row * PortMatrix.Columns + col;
            Logger.LogOperation("LAB_WRITE", portNum,
                $"{s.FullName}: Лаб.{labNumber + 1} = {grade}, порт [{row},{col}]");

            if (needOpen) port.Close();
        }
    }

    // ── Статистика ──────────────────────────────────────────────────────────

    public void PrintStatistics()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("╔══════════════════════════════════════════════════════╗");
        sb.AppendLine($"║  СТАТИСТИКА ГРУПИ: {GroupName,-35}║");
        sb.AppendLine("╠══════════════════════════════════════════════════════╣");
        sb.AppendLine($"║  Спеціальність : {Specialty,-38}║");
        sb.AppendLine($"║  Курс          : {Course,-38}║");
        sb.AppendLine($"║  Студентів     : {GroupSize,-38}║");
        sb.AppendLine($"║  Сер. бал      : {AverageGroupGrade,-38:F2}║");
        sb.AppendLine($"║  Відмінників   : {GetExcellentStudents().Count,-38}║");
        sb.AppendLine($"║  Невстигаючих  : {GetFailingStudents().Count,-38}║");
        sb.AppendLine($"║  Відкрит.портів: {Matrix.CountOpenPorts(),-38}║");
        sb.AppendLine("╚══════════════════════════════════════════════════════╝");

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write(sb.ToString());
        Console.ResetColor();
    }

    // ── Збереження JSON ────────────────────────────────────────────────────

    private static readonly JsonSerializerOptions _json = new()
    {
        WriteIndented = true,
        Converters    = { new JsonStringEnumConverter() }
    };

    public void SaveToFile(string filePath)
    {
        var dto = new GroupDto2
        {
            GroupName = GroupName,
            Specialty = Specialty,
            Course    = Course,
            Students  = _students.Select(s => new StudentDto2
            {
                FullName         = s.FullName,
                RecordBookNumber = s.RecordBookNumber,
                DateOfBirth      = s.DateOfBirth,
                PersonalEmail    = s.PersonalEmail,
                EnrollmentDate   = s.EnrollmentDate,
                Status           = s.Status,
                AverageGrade     = s.AverageGrade,
                Notes            = s.Notes,
                Grades           = s.GradeJournal.GetGradesDictionary(),
                LabGrades        = s.GetLabGrades(),
                AssignedRow      = s.AssignedRow,
                AssignedCol      = s.AssignedCol
            }).ToList()
        };
        File.WriteAllText(filePath, JsonSerializer.Serialize(dto, _json));
    }

    public void LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл '{filePath}' не знайдено.");

        var dto = JsonSerializer.Deserialize<GroupDto2>(File.ReadAllText(filePath), _json)
                  ?? throw new InvalidDataException("Невірний формат файлу.");

        GroupName = dto.GroupName;
        Specialty = dto.Specialty;
        Course    = dto.Course;
        _students.Clear();

        foreach (var d in dto.Students)
        {
            var s = new Student
            {
                FullName         = d.FullName,
                RecordBookNumber = d.RecordBookNumber,
                DateOfBirth      = d.DateOfBirth,
                PersonalEmail    = d.PersonalEmail,
                EnrollmentDate   = d.EnrollmentDate,
                Status           = d.Status,
                Notes            = d.Notes,
                AssignedRow      = d.AssignedRow,
                AssignedCol      = d.AssignedCol
            };
            s.SetAverageGradeDirectly(d.AverageGrade);
            if (d.Grades.Count > 0) s.GradeJournal.LoadFromDictionary(d.Grades);
            for (int i = 0; i < Math.Min(d.LabGrades.Length, Student.LabCount); i++)
                s.AddLabGrade(i, d.LabGrades[i]);
            _students.Add(s);
        }
    }
}
