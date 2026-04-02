namespace Bread.Enum;

public static class BreadEnumExtensions
{
    public static string ToName<TEnum>(this TEnum value)
        where TEnum : struct, global::System.Enum
    {
        return BreadEnum.ToName(value);
    }

    public static string ToLabel<TEnum>(this TEnum value)
        where TEnum : struct, global::System.Enum
    {
        return BreadEnum.ToLabel(value);
    }
}
