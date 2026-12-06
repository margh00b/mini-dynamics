using System.Globalization;
public static class TelemetryParser
{
    public static bool TryParse(string text, out Telemetry? telemetry)
    {
        telemetry = null;
        var p = text.Trim().Split('|');
        if (p.Length != 5 || p[0] != "T") return false;
        var ci = CultureInfo.InvariantCulture;
        if (!double.TryParse(p[2], NumberStyles.Float, ci, out var angle))
            return false;
        if (!double.TryParse(p[3], NumberStyles.Float, ci, out var temp))
            return false;
        if (!long.TryParse(p[4], NumberStyles.Integer, ci, out var seq))
            return false;
        telemetry = new Telemetry(p[1], angle, temp, seq);
        return true;
    }
}