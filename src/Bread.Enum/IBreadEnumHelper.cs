namespace Bread.Enum;

public interface IBreadEnumHelper
{
    global::System.Type EnumType { get; }

    global::System.Array GetValues();

    string[] GetNames();

    string[] GetLabels();

    bool IsDefined(int value);

    string ToName(object value);

    string ToLabel(object value);

    bool TryParse(string? text, bool ignoreCase, out object? value);

    bool TryFromLabel(string? text, bool ignoreCase, out object? value);
}