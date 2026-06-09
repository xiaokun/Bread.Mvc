using System.Diagnostics.CodeAnalysis;

namespace Bread.Utility;

/// <summary>
/// current state of an endpoint device.<br/>
/// https://docs.microsoft.com/en-us/windows/win32/coreaudio/device-state-xxx-constants
/// </summary>
public enum DeviceState : uint
{
    None = 0,
    Active = 0x00000001,
    Disabled = 0x00000002,
    NotPresent = 0x00000004, // removed or disabled
    Unplugged = 0x00000008,
    Removed = 0x00000010,
}

public class Device : ListItemNode<string>, IParsable<Device>
{
    public bool State { get; protected set; }

    public static readonly Device Empty = new() { Title = "无", Value = string.Empty };

    /// <summary>
    /// 可用状态
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 被拔出
    /// </summary>
    public bool IsUnPluged { get; set; } = false;

    /// <summary>
    /// 被移除
    /// </summary>
    public bool IsRemoved { get; set; } = false;

    /// <summary>
    /// 被禁用
    /// </summary>
    public bool IsDisabled { get; set; } = false;

    public Device()
    {
    }

    public Device(string title, string value, bool state = true)
        : base(title, value)
    {
        State = state;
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

    public bool Equals(Device d2)
    {
        if (d2 == this) return true;
        if (this.Value != d2.Value) return false;
        return true;
    }

    public string SaveTo()
    {
        if (this == Device.Empty) return "";
        return $"{Title}||{Value}";
    }

    public bool TryParse(string content)
    {
        if (string.IsNullOrEmpty(content)) return false;
        var splits = content.Split(["||"], StringSplitOptions.RemoveEmptyEntries);
        if (splits.Length != 2) {
            Title = content;
            Value = content;
            return true;
        }
        Title = splits[0];
        Value = splits[1];
        return true;
    }

    public static Device Parse(string s, IFormatProvider? provider)
    {
        if (TryParse(s, provider, out var result))
            return result;
        throw new FormatException($"无法将 \"{s}\" 解析为 Device，预期格式为 \"Title||Value\"");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Device result)
    {
        result = default;
        if (string.IsNullOrEmpty(s)) return false;

        var device = new Device();
        if (device.TryParse(s)) {
            result = device;
            return true;
        }
        return false;
    }
}