namespace Praktuchna_2_Stepoviy;

/// <summary>
/// Клас логування операцій над портами за допомогою StringBuilder.
/// </summary>
public class PortLogger
{
    private readonly System.Text.StringBuilder _log = new();
    private int _entryCount;

    public int EntryCount => _entryCount;

    /// <summary>Додає запис до логу.</summary>
    public void LogOperation(string operation, int portNumber, string details)
    {
        if (string.IsNullOrWhiteSpace(operation))
            throw new ArgumentException("Назва операції не може бути порожньою.", nameof(operation));

        _entryCount++;
        _log.Append('[')
            .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            .Append("] #")
            .Append(_entryCount)
            .Append(' ')
            .Append(operation.ToUpperInvariant().PadRight(15))
            .Append(" | Port ")
            .Append(portNumber.ToString("D3"))
            .Append(" | ")
            .AppendLine(details);
    }

    /// <summary>Повертає повний лог як рядок.</summary>
    public string GetFullLog()
    {
        if (_entryCount == 0)
            return "(Лог порожній)";

        var header = new System.Text.StringBuilder();
        header.AppendLine("╔══════════════════════════════════════════════════════════════════╗");
        header.AppendLine($"║  ПОЛ ЛОГ ПОРТІВ | Записів: {_entryCount,-38}║");
        header.AppendLine("╠══════════════════════════════════════════════════════════════════╣");
        header.Append(_log);
        header.AppendLine("╚══════════════════════════════════════════════════════════════════╝");
        return header.ToString();
    }

    /// <summary>Зберігає лог у текстовий файл.</summary>
    public void SaveLogToFile(string filePath = "port_log.txt")
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

        File.WriteAllText(filePath, GetFullLog(), System.Text.Encoding.UTF8);
        Console.WriteLine($"  Лог збережено у '{filePath}' ({_entryCount} записів).");
    }

    /// <summary>Генерує демонстраційний лог із 100+ записів (StringBuilder ефективність).</summary>
    public void GenerateHeavyReport(int count = 120)
    {
        for (int i = 0; i < count; i++)
        {
            int port   = i % 256;
            string op  = (i % 4) switch { 0 => "OPEN", 1 => "WRITE", 2 => "READ", _ => "CLOSE" };
            string det = $"Авто-запис #{i + 1}: байт={i % 256}, статус=OK";
            LogOperation(op, port, det);
        }
    }

    /// <summary>Очищає лог.</summary>
    public void Clear()
    {
        _log.Clear();
        _entryCount = 0;
    }
}
