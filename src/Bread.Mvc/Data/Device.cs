using System.Diagnostics.CodeAnalysis;

namespace Bread.Mvc;

public class Device : ListItemNode<string>, IEquatable<Device>, IParsable<Device>
{
    public static readonly Device Empty = new Device() { Title = "无" };

    public bool Active { get; set; } = true;

    public Device()
    {
    }

    public Device(string name, string path, bool active) :
        base(name, path)
    {
        Active = active;
    }

    public static bool IsEmpty(Device d)
    {
        if (d == null) return true;
        if (d == Device.Empty) return true;
        if (string.IsNullOrEmpty(d.Value)) return true;
        return false;
    }

    public static bool IsEquals(Device d1, Device d2)
    {
        if (d2 == d1) return true;
        if (d1.Value != d2.Value) return false;
        return true;
    }

    public bool Equals(Device? d2)
    {
        if (d2 == this) return true;
        if (d2 == null) return false;
        if (this.Value != d2.Value) return false;
        return true;
    }

    public string SaveTo()
    {
        if (this == Device.Empty) return "";
        return $"{Title}||{Value}";
    }

    public static Device Parse(string s, IFormatProvider? provider)
    {
        if (Device.TryParse(s, provider, out var device)) {
            return device;
        }
        return Device.Empty;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Device result)
    {
        result = new Device();

        if (string.IsNullOrEmpty(s)) return false;

        var splits = s.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
        if (splits.Length != 2) {
            result.Title = s;
            result.Value = s;
            return true;
        }

        result.Title = splits[0];
        result.Value = splits[1];
        return true;
    }
}
