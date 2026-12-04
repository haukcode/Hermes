namespace Hermes.Prototype.Models;

public sealed class MonitorInfo
{
    public MonitorInfo(
        string deviceName,
        int left,
        int top,
        int right,
        int bottom,
        int workLeft,
        int workTop,
        int workRight,
        int workBottom,
        bool isPrimary)
    {
        DeviceName = deviceName;
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
        WorkLeft = workLeft;
        WorkTop = workTop;
        WorkRight = workRight;
        WorkBottom = workBottom;
        IsPrimary = isPrimary;
    }

    // Public setters are required by the WinUI XAML binding/type-info generator.
    public string DeviceName { get; set; }
    public int Left { get; set; }
    public int Top { get; set; }
    public int Right { get; set; }
    public int Bottom { get; set; }
    public int WorkLeft { get; set; }
    public int WorkTop { get; set; }
    public int WorkRight { get; set; }
    public int WorkBottom { get; set; }
    public bool IsPrimary { get; set; }

    public int Width => Right - Left;
    public int Height => Bottom - Top;
    public int WorkWidth => WorkRight - WorkLeft;
    public int WorkHeight => WorkBottom - WorkTop;

    public string Label => $"{DeviceName}{(IsPrimary ? " · Principal" : string.Empty)}";
    public string GeometryLabel =>
        $"Área física: {Left},{Top} — {Right},{Bottom} · {Width} × {Height} px · Área de trabajo: {WorkWidth} × {WorkHeight} px";
}
