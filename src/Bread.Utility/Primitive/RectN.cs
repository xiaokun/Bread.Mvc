using System.Diagnostics.CodeAnalysis;

namespace Bread.Utility;

public struct RectN : IEquatable<RectN>, IParsable<RectN>
{
    /// <summary>
    /// (0, 0, 0, 0)
    /// </summary>
    public static readonly RectN Empty = new RectN();

    /// <summary>
    /// (0, 0, 1, 1)
    /// </summary>
    public static readonly RectN Identity = new RectN(0, 0, 1, 1);

    public int X { get; set; } = 0;

    public int Y { get; set; } = 0;

    public int Width { get; set; } = 0;

    public int Height { get; set; } = 0;

    public int Top => Y;

    public int Left => X;

    public int W => Width;

    public int H => Height;

    public SizeN Size => new SizeN(Width, Height);

    public bool IsEmpty => Width == 0 || Height == 0;

    public RectN()
    {
    }

    public RectN(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// return (0, 0, 1, 1) if invalid, otherwise return itself
    /// </summary>
    /// <returns></returns>
    public RectN IdentityIfInvalid()
    {
        if (Width <= 0) return new RectN(0, 0, 1, 1);
        if (Height <= 0) return new RectN(0, 0, 1, 1);
        return this;
    }

    public bool Contains(int x, int y)
    {
        if (x < X) return false;
        if (x > X + Width) return false;
        if (y < Y) return false;
        if (y > Y + Height) return false;
        return true;
    }

    public RectN Clip(int dstW, int dstH)
    {
        var l = X < 0 ? 0 : X;
        var r = X + Width > dstW ? dstW : X + Width;
        var t = Y < 0 ? 0 : Y;
        var b = Y + Height > dstH ? dstH : Y + Height;
        return new RectN(l, t, r - l, b - t);
    }


    public RectN Clone()
    {
        return new RectN(X, Y, Width, Height);
    }

    public RectD ToRectD()
    {
        return new RectD(X, Y, Width, Height);
    }

    /// <summary>
    /// 返回子区域
    /// </summary>
    /// <param name="rc">无量纲归一化位置</param>
    /// <returns></returns>
    public RectN Sub(RectD rc)
    {
        return new RectN((int)(X + rc.X * Width), (int)(Y + rc.Y * Height)
            , (int)(Width * rc.Width), (int)(Height * rc.Height));
    }

    public bool Contains(PointN pt)
    {
        return Contains(pt.X, pt.Y);
    }

    public void Inflate(int width, int height)
    {
        this.X -= width;
        this.Y -= height;
        this.Width += 2 * width;
        this.Height += 2 * height;
    }

    public void Intersect(RectN rect)
    {
        RectN result = RectN.Intersect(rect, this);

        this.X = result.X;
        this.Y = result.Y;
        this.Width = result.Width;
        this.Height = result.Height;
    }

    public bool IntersectsWith(RectN rect)
    {
        return (rect.X < this.X + this.Width) &&
        (this.X < (rect.X + rect.Width)) &&
        (rect.Y < this.Y + this.Height) &&
        (this.Y < rect.Y + rect.Height);
    }

    public RectD IntersectThenNormalize(int dstW, int dstH)
    {
        var l = X < 0 ? 0 : X;
        var r = X + Width > dstW ? dstW : X + Width;
        var t = Y < 0 ? 0 : Y;
        var b = Y + Height > dstH ? dstH : Y + Height;
        return new RectD((l - X) / (double)Width, (t - Y) / (double)Height,
            (r - l) / (double)Width, (b - t) / (double)Height);
    }

    public void Offset(int x, int y)
    {
        this.X += x;
        this.Y += y;
    }

    public static RectN Intersect(RectN a, RectN b)
    {
        int x1 = Math.Max(a.X, b.X);
        int x2 = Math.Min(a.X + a.Width, b.X + b.Width);
        int y1 = Math.Max(a.Y, b.Y);
        int y2 = Math.Min(a.Y + a.Height, b.Y + b.Height);

        if (x2 >= x1 && y2 >= y1) {
            return new RectN(x1, y1, x2 - x1, y2 - y1);
        }
        return new RectN(0, 0, 0, 0);
    }

    public static RectN Inflate(RectN rect, int x, int y)
    {
        RectN r = rect;
        r.Inflate(x, y);
        return r;
    }

    public RectD Normalize(double w, double h)
    {
        return new RectD(X / w, Y / h, Width / w, Height / h);
    }

    public bool Equals(RectN o)
    {
        if (X != o.X) return false;
        if (Y != o.Y) return false;
        if (Width != o.Width) return false;
        if (Height != o.Height) return false;
        return true;
    }

    public override string ToString()
    {
        return $"({X},{Y},{W},{H})";
    }

    public static RectN Parse(string s, IFormatProvider? provider)
    {
        _ = TryParse(s, provider, out var result);
        return result;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out RectN result)
    {
        result = Empty;

        if (s == null) return false;
        if (s.StartsWith('(') == false) return false;
        if (s.EndsWith(')') == false) return false;
        if (s.Length < 9) return false;
        var splits = s.Substring(1, s.Length - 2).Split(',');
        if (splits.Length != 4) return false;

        if (int.TryParse(splits[0], out var x) == false) return false;
        if (int.TryParse(splits[1], out var y) == false) return false;
        if (int.TryParse(splits[2], out var w) == false) return false;
        if (int.TryParse(splits[3], out var h) == false) return false;

        result.X = x;
        result.Y = y;
        result.Width = w;
        result.Height = h;
        return true;
    }
}