namespace Praktuchna_2_Stepoviy;

/// <summary>
/// Матриця портів вводу/виводу 16×16 (двовимірний масив Port[,]).
/// </summary>
public class PortMatrix
{
    public const int Rows    = 16;
    public const int Columns = 16;

    private readonly Port[,] _matrix;

    public PortMatrix()
    {
        _matrix = new Port[Rows, Columns];
        Initialize();
    }

    /// <summary>Ініціалізує матрицю: створює Port для кожної клітинки.</summary>
    private void Initialize()
    {
        string[] deviceNames = { "USB", "COM", "LPT", "GPIO", "I2C", "SPI", "UART", "CAN",
                                  "ETH", "PWM", "ADC", "DAC", "IR", "BT", "WiFi", "NFC" };
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
            {
                int portNum = r * Columns + c;
                string deviceName = $"{deviceNames[r % deviceNames.Length]}-{portNum:D3}";
                _matrix[r, c] = new Port(portNum, deviceName);
            }
    }

    private void ValidateIndex(int row, int col)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Columns)
            throw new IndexOutOfRangeException(
                $"Індекс [{row},{col}] виходить за межі матриці {Rows}×{Columns}.");
    }

    public Port GetPort(int row, int col)
    {
        ValidateIndex(row, col);
        return _matrix[row, col];
    }

    public void OpenPort(int row, int col)
    {
        ValidateIndex(row, col);
        _matrix[row, col].Open();
    }

    public void ClosePort(int row, int col)
    {
        ValidateIndex(row, col);
        _matrix[row, col].Close();
    }

    public void WriteToPort(int row, int col, byte[] data)
    {
        ValidateIndex(row, col);
        _matrix[row, col].Write(data);
    }

    public byte[] ReadFromPort(int row, int col)
    {
        ValidateIndex(row, col);
        return _matrix[row, col].Read();
    }

    /// <summary>Сканує матрицю і повертає список усіх відкритих портів.</summary>
    public List<Port> ScanMatrix()
    {
        var openPorts = new List<Port>();
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
                if (_matrix[r, c].IsOpen)
                    openPorts.Add(_matrix[r, c]);
        return openPorts;
    }

    /// <summary>Знаходить усі відкриті порти із заданим іменем пристрою.</summary>
    public List<Port> FindByDevice(string deviceName)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
            return new List<Port>();

        var result = new List<Port>();
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
                if (_matrix[r, c].IsOpen &&
                    _matrix[r, c].DeviceName.Contains(deviceName, StringComparison.OrdinalIgnoreCase))
                    result.Add(_matrix[r, c]);
        return result;
    }

    /// <summary>Повертає кількість відкритих портів.</summary>
    public int CountOpenPorts()
    {
        int count = 0;
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
                if (_matrix[r, c].IsOpen) count++;
        return count;
    }

    /// <summary>Виводить форматовану таблицю стану матриці портів.</summary>
    public string GetMatrixView()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Матриця портів {Rows}×{Columns}  [■ = відкрит, □ = закрит]");
        sb.Append("     ");
        for (int c = 0; c < Columns; c++)
            sb.Append($"{c,3}");
        sb.AppendLine();
        sb.AppendLine("    " + new string('─', Columns * 3 + 1));

        for (int r = 0; r < Rows; r++)
        {
            sb.Append($"{r,3} │");
            for (int c = 0; c < Columns; c++)
                sb.Append(_matrix[r, c].IsOpen ? " ■ " : " □ ");
            sb.AppendLine();
        }
        sb.AppendLine($"Відкрито: {CountOpenPorts()} / {Rows * Columns}");
        return sb.ToString();
    }
}
