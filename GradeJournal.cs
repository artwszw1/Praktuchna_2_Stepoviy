namespace Praktuchna_2_Stepoviy;

/// <summary>
/// Журнал оцінок студента (Dictionary string, double).
/// </summary>
public class GradeJournal
{
    private readonly Dictionary<string, double> _grades =
        new(StringComparer.OrdinalIgnoreCase);

    public int  SubjectCount => _grades.Count;
    public bool HasGrades    => _grades.Count > 0;

    public void AddGrade(string subject, double grade)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Назва предмету не може бути порожньою.");
        if (grade < 0 || grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Оцінка від 0 до 100.");
        _grades[subject.Trim()] = Math.Round(grade, 2);
    }

    public bool RemoveGrade(string subject) => _grades.Remove(subject.Trim());

    public double RecalculateAverage()
    {
        if (_grades.Count == 0) return 0;
        return Math.Round(_grades.Values.Average(), 2);
    }

    public List<(string Subject, double Grade)> GetGrades()
        => _grades.Select(kv => (kv.Key, kv.Value)).OrderBy(x => x.Key).ToList();

    public Dictionary<string, double> GetGradesDictionary() => new(_grades);

    public void LoadFromDictionary(Dictionary<string, double> data)
    {
        _grades.Clear();
        foreach (var (subject, grade) in data)
            _grades[subject] = grade;
    }

    public void PrintJournal()
    {
        if (_grades.Count == 0)
        {
            Console.WriteLine("  Журнал оцінок порожній.");
            return;
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"  {"Предмет",-30} {"Оцінка",8}");
        sb.AppendLine($"  {"─".PadRight(40, '─')}");
        foreach (var (subject, grade) in GetGrades())
            sb.AppendLine($"  {subject,-30} {grade,8:F2}");
        sb.AppendLine($"  {"─".PadRight(40, '─')}");
        sb.AppendLine($"  {"Середній бал:",30} {RecalculateAverage(),8:F2}");

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(sb.ToString());
        Console.ResetColor();
    }
}
