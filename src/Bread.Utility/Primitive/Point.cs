using System.Diagnostics.CodeAnalysis;

namespace Bread.Utility;

public struct PointD : IParsable<PointD>
{
    public double X;

    public double Y;

    public PointD(double x, double y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X.ToString("F5")}, {Y.ToString("F5")})";
    }

    public static PointD Parse(string s, IFormatProvider? provider)
    {
        if (TryParse(s, provider, out var result))
            return result;
        throw new FormatException($"无法将 \"{s}\" 解析为 PointD，预期格式为 \"(X, Y)\"");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out PointD result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(s)) return false;

        s = s.Trim();
        if (!s.StartsWith('(') || !s.EndsWith(')')) return false;

        var inner = s[1..^1].Trim();
        var commaIndex = inner.IndexOf(',');
        if (commaIndex < 0) return false;

        var xStr = inner[..commaIndex].Trim();
        var yStr = inner[(commaIndex + 1)..].Trim();

        if (!double.TryParse(xStr, provider, out var x)) return false;
        if (!double.TryParse(yStr, provider, out var y)) return false;

        result = new PointD(x, y);
        return true;
    }
}

public struct PointN : IParsable<PointN>
{
    public int X;

    public int Y;

    public PointN(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    public static PointN Parse(string s, IFormatProvider? provider)
    {
        if (TryParse(s, provider, out var result))
            return result;
        throw new FormatException($"无法将 \"{s}\" 解析为 PointN，预期格式为 \"(X, Y)\"");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out PointN result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(s)) return false;

        s = s.Trim();
        if (!s.StartsWith('(') || !s.EndsWith(')')) return false;

        var inner = s[1..^1].Trim();
        var commaIndex = inner.IndexOf(',');
        if (commaIndex < 0) return false;

        var xStr = inner[..commaIndex].Trim();
        var yStr = inner[(commaIndex + 1)..].Trim();

        if (!int.TryParse(xStr, provider, out var x)) return false;
        if (!int.TryParse(yStr, provider, out var y)) return false;

        result = new PointN(x, y);
        return true;
    }
}

public static class PointHelper
{
    public static void FillTo(this List<double> list, PointD[] points)
    {
        list.Clear();
        foreach (var p in points) {
            list.Add(p.X);
            list.Add(p.Y);
        }
    }

    public static PointD[] ToPoints(this List<double> list)
    {
        var count = list.Count / 2;
        var ps = new PointD[count];
        if (count == 0) return ps;
        for (int i = 0; i < count; i++) {
            ps[i] = new PointD(list[i * 2], list[i * 2 + 1]);
        }
        return ps;
    }
}