using System.Diagnostics.CodeAnalysis;

namespace Bread.Utility;

public struct SizeD : IParsable<SizeD>
{
    public double Width;

    public double Height;

    public double W => Width;

    public double H => Height;

    public static SizeD Empty { get; } = new(0, 0);

    public SizeD(double w, double h)
    {
        Width = w;
        Height = h;
    }

    public SizeN ToSizeN()
    {
        return new SizeN((int)Width, (int)Height);
    }

    public override string ToString()
    {
        return $"({Width.ToString("F5")}, {Height.ToString("F5")})";
    }

    public static SizeD Parse(string s, IFormatProvider? provider)
    {
        if (TryParse(s, provider, out var result))
            return result;
        throw new FormatException($"无法将 \"{s}\" 解析为 SizeD，预期格式为 \"(Width, Height)\"");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out SizeD result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(s)) return false;

        s = s.Trim();
        if (!s.StartsWith('(') || !s.EndsWith(')')) return false;

        var inner = s[1..^1].Trim();
        var commaIndex = inner.IndexOf(',');
        if (commaIndex < 0) return false;

        var wStr = inner[..commaIndex].Trim();
        var hStr = inner[(commaIndex + 1)..].Trim();

        if (!double.TryParse(wStr, provider, out var w)) return false;
        if (!double.TryParse(hStr, provider, out var h)) return false;

        result = new SizeD(w, h);
        return true;
    }
}

public struct SizeN : IParsable<SizeN>
{
    public int Width;

    public int Height;

    public int W => Width;

    public int H => Height;

    public bool IsEmpty => Width == 0 || Height == 0;

    public static SizeN Empty { get; } = new(0, 0);

    public SizeN(int w, int h)
    {
        Width = w;
        Height = h;
    }

    public SizeD ToSizeD()
    {
        return new SizeD(Width, Height);
    }

    public override string ToString()
    {
        return $"({Width}, {Height})";
    }

    public static SizeN Parse(string s, IFormatProvider? provider)
    {
        if (TryParse(s, provider, out var result))
            return result;
        throw new FormatException($"无法将 \"{s}\" 解析为 SizeN，预期格式为 \"(Width, Height)\"");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out SizeN result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(s)) return false;

        s = s.Trim();
        if (!s.StartsWith('(') || !s.EndsWith(')')) return false;

        var inner = s[1..^1].Trim();
        var commaIndex = inner.IndexOf(',');
        if (commaIndex < 0) return false;

        var wStr = inner[..commaIndex].Trim();
        var hStr = inner[(commaIndex + 1)..].Trim();

        if (!int.TryParse(wStr, provider, out var w)) return false;
        if (!int.TryParse(hStr, provider, out var h)) return false;

        result = new SizeN(w, h);
        return true;
    }
}

