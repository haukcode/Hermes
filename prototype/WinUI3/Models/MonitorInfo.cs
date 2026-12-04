namespace Hermes.Prototype.Models;

public sealed record MonitorInfo(
    string DeviceName,
    int Left,
    int Top,
    int Right,
    int Bottom,
    int WorkLeft,
    int WorkTop,
    int WorkRight,
    int WorkBottom,
    bool IsPrimary)
{
    public int Width => Right - Left;
    public int Height => Bottom - Top;
    public int WorkWidth => WorkRight - WorkLeft;
    public int WorkHeight => WorkBottom - WorkTop;

    public string Label => $"{DeviceName}{(IsPrimary ? " · Principal" : string.Empty)}";
    public string GeometryLabel =>
        $"Área física: {Left},{Top} — {Right},{Bottom} · {Width} × {Height} px · Área de trabajo: {WorkWidth} × {WorkHeight} px";
}
