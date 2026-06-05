using System.Collections.Concurrent;

namespace Bread.Enum;

public static class BreadEnum
{
    private static readonly ConcurrentDictionary<Type, Func<IBreadEnumHelper>> _helperFactories = new();
    private static readonly ConcurrentDictionary<Type, IBreadEnumHelper> _helpers = new();

    public static bool Register(Type enumType, Func<IBreadEnumHelper> helperFactory)
    {
        return _helperFactories.TryAdd(enumType, helperFactory);
    }

    public static TEnum[] GetValues<TEnum>()
        where TEnum : struct, global::System.Enum
    {
        return (TEnum[])GetHelperOrThrow<TEnum>().GetValues();
    }

    public static string[] GetNames<TEnum>()
        where TEnum : struct, global::System.Enum
    {
        return GetHelperOrThrow<TEnum>().GetNames();
    }

    public static string[] GetLabels<TEnum>()
        where TEnum : struct, global::System.Enum
    {
        return GetHelperOrThrow<TEnum>().GetLabels();
    }

    public static bool IsDefined<TEnum>(int value)
        where TEnum : struct, global::System.Enum
    {
        return GetHelperOrThrow<TEnum>().IsDefined(value);
    }

    internal static string ToName<TEnum>(TEnum value)
        where TEnum : struct, global::System.Enum
    {
        return GetHelperOrThrow<TEnum>().ToName(value!);
    }

    internal static string ToLabel<TEnum>(TEnum value)
        where TEnum : struct, global::System.Enum
    {
        return GetHelperOrThrow<TEnum>().ToLabel(value!);
    }

    public static bool TryParse<TEnum>(string? text, out TEnum value, bool ignoreCase = false)
        where TEnum : struct, global::System.Enum
    {
        var helper = GetHelperOrThrow<TEnum>();
        if (helper.TryParse(text, ignoreCase, out var parsed)
            && parsed is TEnum typed) {
            value = typed;
            return true;
        }

        value = default;
        return false;
    }

    public static bool TryFromLabel<TEnum>(string? text, out TEnum value, bool ignoreCase = false)
        where TEnum : struct, global::System.Enum
    {
        var helper = GetHelperOrThrow<TEnum>();
        if (helper.TryFromLabel(text, ignoreCase, out var parsed)
            && parsed is TEnum typed) {
            value = typed;
            return true;
        }

        value = default;
        return false;
    }

    private static bool TryGetHelper<TEnum>(out IBreadEnumHelper helper)
        where TEnum : struct, global::System.Enum
    {
        var enumType = typeof(TEnum);
        if (_helperFactories.ContainsKey(enumType) == false) {
            throw new InvalidDataException($"{enumType.FullName} not registed");
        }

        if (_helpers.TryGetValue(enumType, out var existing)) {
            helper = existing;
            return true;
        }

        if (_helperFactories.TryGetValue(enumType, out var factory)) {
            helper = _helpers.GetOrAdd(enumType, _ => factory());
            return true;
        }

        helper = null!;
        return false;
    }

    private static IBreadEnumHelper GetHelperOrThrow<TEnum>()
        where TEnum : struct, global::System.Enum
    {
        if (TryGetHelper<TEnum>(out var helper)) {
            return helper;
        }

        throw new NotSupportedException(
            $"Enum helper not registered for '{typeof(TEnum).FullName}'. " +
            "Please mark enum with [BreadEnum] and ensure source generation is enabled.");
    }
}
