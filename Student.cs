using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.RegularExpressions;
using System.Text.Json.Serialization;

namespace Praktuchna_2_Stepoviy;

/// <summary>
/// Статус студента.
/// </summary>
public enum StudentStatus
{
    Active,
    AcademicLeave,
    Expelled,
    Graduated
}

/// <summary>
/// Клас Student — розширений відносно ПР №1.
/// Додано: byte[] LabGrades (одновимірний масив 10 елементів), ICloneable.
/// </summary>
public class Student : ICloneable
{
    public const int LabCount = 10;

    private string   _fullName        = string.Empty;
    private DateTime _dateOfBirth;
    private string   _recordBookNumber = string.Empty;
    private double   _averageGrade;
    private string   _personalEmail   = string.Empty;

    // === одновимірний масив оцінок за лаби ===
    private readonly byte[] _labGrades = new byte[LabCount];
    private int _labGradesCount;

    // === прив'язка до порту ===
    public int? AssignedRow { get; set; }
    public int? AssignedCol { get; set; }
    public bool HasPort => AssignedRow.HasValue && AssignedCol.HasValue;

    // ── Властивості (такі самі як у ПР №1) ──────────────────────────────

    public required string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 5)
                throw new ArgumentException("ПІБ має містити мінімум 5 символів.");
            _fullName = value.Trim();
        }
    }

    public required string RecordBookNumber
    {
        get => _recordBookNumber;
        set
        {
            if (!Regex.IsMatch(value ?? "", @"^\d{8}$"))
                throw new ArgumentException("Номер залікової має бути 8-значним числом.");
            _recordBookNumber = value!;
        }
    }

    public DateTime DateOfBirth
    {
        get => _dateOfBirth;
        set
        {
            if (value >= DateTime.Today)
                throw new ArgumentException("Дата народження повинна бути в минулому.");
            if (value < new DateTime(1900, 1, 1))
                throw new ArgumentException("Некоректна дата народження.");
            _dateOfBirth = value;
        }
    }

    public string PersonalEmail
    {
        get => _personalEmail;
        set
        {
            if (!string.IsNullOrEmpty(value) &&
                !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Некоректний формат email.");
            _personalEmail = value ?? string.Empty;
        }
    }

    public double AverageGrade
    {
        get => _averageGrade;
        private set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Середній бал від 0 до 100.");
            _averageGrade = Math.Round(value, 2);
        }
    }

    public int Age => CalculateAge();

    public DateTime EnrollmentDate { get; init; } = DateTime.Today;
    public StudentStatus Status { get; set; }     = StudentStatus.Active;
    public string Notes { get; set; }             = string.Empty;
    public GradeJournal GradeJournal { get; }     = new GradeJournal();

    // ── Конструктори ─────────────────────────────────────────────────────

    [JsonConstructor, SetsRequiredMembers]
#pragma warning disable CS8618
    public Student() { }
#pragma warning restore CS8618

    [SetsRequiredMembers]
    public Student(string fullName, string recordBookNumber, DateTime dateOfBirth,
                   string personalEmail, DateTime enrollmentDate)
    {
        FullName         = fullName;
        RecordBookNumber = recordBookNumber;
        DateOfBirth      = dateOfBirth;
        PersonalEmail    = personalEmail;
        EnrollmentDate   = enrollmentDate;
    }

    // ── Методи ПР №1 ─────────────────────────────────────────────────────

    public void SetAverageGradeDirectly(double grade) => AverageGrade = grade;
    public bool IsExcellent() => AverageGrade >= 90;
    public bool IsFailing()   => AverageGrade <  60 && AverageGrade > 0;

    public int CalculateAge()
    {
        var today = DateTime.Today;
        int age   = today.Year - _dateOfBirth.Year;
        if (_dateOfBirth.Date > today.AddYears(-age)) age--;
        return age;
    }

    public int GetYearsToGraduation()
    {
        const int Years = 4;
        int left = EnrollmentDate.AddYears(Years).Year - DateTime.Today.Year;
        return Math.Max(0, left);
    }

    public string GetStatusDisplay() => Status switch
    {
        StudentStatus.Active        => "Активний",
        StudentStatus.AcademicLeave => "Академічна відпустка",
        StudentStatus.Expelled      => "Відрахований",
        StudentStatus.Graduated     => "Випускник",
        _                           => Status.ToString()
    };

    public void UpdateAverageGrade(double grade)
    {
        if (GradeJournal.HasGrades)
        {
            double avg = GradeJournal.RecalculateAverage();
            AverageGrade = avg;
        }
        else
        {
            AverageGrade = grade;
        }
    }

    // ── Нові методи ПР №2: LabGrades ─────────────────────────────────────

    /// <summary>Додає оцінку за лабораторну (номер 0–9).</summary>
    public void AddLabGrade(int labNumber, byte grade)
    {
        if (labNumber < 0 || labNumber >= LabCount)
            throw new IndexOutOfRangeException($"Номер лабораторної від 0 до {LabCount - 1}.");
        if (grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Оцінка від 0 до 100.");
        _labGrades[labNumber] = grade;
        if (labNumber >= _labGradesCount) _labGradesCount = labNumber + 1;
    }

    /// <summary>Повертає середній бал за лабораторні (з тільки виставлених).</summary>
    public double GetAverageLabGrade()
    {
        if (_labGradesCount == 0) return 0;
        double sum = 0;
        for (int i = 0; i < _labGradesCount; i++) sum += _labGrades[i];
        return Math.Round(sum / _labGradesCount, 2);
    }

    /// <summary>Повертає відсортований масив оцінок (не змінює оригінал).</summary>
    public byte[] GetSortedLabGrades()
    {
        byte[] copy = (byte[])_labGrades.Clone();
        Array.Sort(copy);
        return copy;
    }

    public byte[] GetLabGrades() => (byte[])_labGrades.Clone();

    // ── ShowDetailedInfo (використовує StringBuilder) ────────────────────

    public void ShowDetailedInfo()
    {
        var sb = new StringBuilder();
        sb.AppendLine("╔══════════════════════════════════════════════════════╗");
        sb.AppendLine($"║  СТУДЕНТ: {FullName,-44}║");
        sb.AppendLine("╠══════════════════════════════════════════════════════╣");
        sb.AppendLine($"║  Залікова  : {RecordBookNumber,-41}║");
        sb.AppendLine($"║  Дата нар. : {DateOfBirth:dd.MM.yyyy,-41}║");
        sb.AppendLine($"║  Вік       : {Age} р.{"",38}║");
        sb.AppendLine($"║  Email     : {PersonalEmail,-41}║");
        sb.AppendLine($"║  Зараховано: {EnrollmentDate:dd.MM.yyyy,-41}║");
        sb.AppendLine($"║  Статус    : {GetStatusDisplay(),-41}║");
        sb.AppendLine($"║  Сер. бал  : {AverageGrade,-41}║");

        // Лабораторні оцінки
        sb.AppendLine("╠══════════════════════════════════════════════════════╣");
        sb.Append("║  Лаби      : ");
        for (int i = 0; i < LabCount; i++)
            sb.Append($"Л{i + 1}={_labGrades[i],3} ");
        sb.AppendLine("║");
        sb.AppendLine($"║  Сер. (лаб): {GetAverageLabGrade(),-41}║");

        // Порт
        if (HasPort)
            sb.AppendLine($"║  Порт      : [{AssignedRow},{AssignedCol}]{"",37}║");

        if (!string.IsNullOrWhiteSpace(Notes))
            sb.AppendLine($"║  Нотатки   : {Notes,-41}║");

        sb.AppendLine("╚══════════════════════════════════════════════════════╝");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write(sb.ToString());
        Console.ResetColor();
    }

    public object Clone()
    {
        var copy = new Student
        {
            FullName         = FullName,
            RecordBookNumber = RecordBookNumber,
            DateOfBirth      = DateOfBirth,
            PersonalEmail    = PersonalEmail,
            Status           = Status,
            Notes            = Notes,
            AssignedRow      = AssignedRow,
            AssignedCol      = AssignedCol
        };
        copy.SetAverageGradeDirectly(AverageGrade);
        for (int i = 0; i < LabCount; i++)
            copy._labGrades[i] = _labGrades[i];
        copy._labGradesCount = _labGradesCount;
        return copy;
    }

    public override string ToString() =>
        $"{RecordBookNumber,-10} {FullName,-30} {AverageGrade,6:F2}  {GetStatusDisplay()}";
}
