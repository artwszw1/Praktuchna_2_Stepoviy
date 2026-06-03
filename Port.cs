namespace Praktuchna_2_Stepoviy;

/// <summary>
/// Клас симуляції порту вводу/виводу.
/// Реалізує ICloneable для можливості копіювання стану порту.
/// </summary>
public class Port : ICloneable
{
    public const int BufferSize = 64;

    private bool _isOpen;

    public int PortNumber { get; }
    public byte[] DataBuffer { get; }
    public string DeviceName { get; }
    public bool IsOpen => _isOpen;
    public DateTime? LastActivityTime { get; private set; }

    public Port(int portNumber, string deviceName = "Unknown")
    {
        if (portNumber < 0)
            throw new ArgumentOutOfRangeException(nameof(portNumber), "Номер порту не може бути від'ємним.");
        if (string.IsNullOrWhiteSpace(deviceName))
            throw new ArgumentException("Назва пристрою не може бути порожньою.", nameof(deviceName));

        PortNumber   = portNumber;
        DeviceName   = deviceName.Trim();
        DataBuffer   = new byte[BufferSize];
        _isOpen      = false;
    }

    private Port(Port other)
    {
        PortNumber        = other.PortNumber;
        DeviceName        = other.DeviceName;
        _isOpen           = other._isOpen;
        LastActivityTime  = other.LastActivityTime;
        DataBuffer        = (byte[])other.DataBuffer.Clone();
    }

    public void Open()
    {
        if (_isOpen) throw new InvalidOperationException($"Порт {PortNumber} вже відкрито.");
        _isOpen          = true;
        LastActivityTime = DateTime.Now;
    }

    public void Close()
    {
        if (!_isOpen) throw new InvalidOperationException($"Порт {PortNumber} вже закрито.");
        _isOpen          = false;
        LastActivityTime = DateTime.Now;
    }

    /// <summary>Записує дані в DataBuffer (з обрізкою до 64 байт).</summary>
    public void Write(byte[] data)
    {
        if (!_isOpen)
            throw new PortClosedException(PortNumber);
        if (data == null || data.Length == 0)
            throw new ArgumentException("Дані не можуть бути порожніми.", nameof(data));

        int length = Math.Min(data.Length, BufferSize);
        Array.Clear(DataBuffer, 0, DataBuffer.Length);
        Array.Copy(data, DataBuffer, length);
        LastActivityTime = DateTime.Now;
    }

    /// <summary>Читає дані з DataBuffer.</summary>
    public byte[] Read()
    {
        if (!_isOpen)
            throw new PortClosedException(PortNumber);

        LastActivityTime = DateTime.Now;
        return (byte[])DataBuffer.Clone();
    }

    public void ClearBuffer() => Array.Clear(DataBuffer, 0, DataBuffer.Length);

    public object Clone() => new Port(this);

    public override string ToString()
    {
        string status = _isOpen ? "ВІДКР" : "ЗАКР ";
        string activity = LastActivityTime.HasValue
            ? LastActivityTime.Value.ToString("HH:mm:ss")
            : "—";
        return $"[{PortNumber,4}] {status} | {DeviceName,-20} | Остання активність: {activity}";
    }
}

/// <summary>Власний виняток для закритого порту.</summary>
public class PortClosedException : Exception
{
    public int PortNumber { get; }

    public PortClosedException(int portNumber)
        : base($"Порт {portNumber} закрито. Відкрийте порт перед використанням.")
    {
        PortNumber = portNumber;
    }
}
