namespace Bread.Enum;

/// <summary>
/// Specifies a display label for an enum field.
/// </summary>
[global::System.AttributeUsage(global::System.AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
public sealed class LabelAttribute : global::System.Attribute
{
    public LabelAttribute(string label)
    {
        Label = label;
    }

    public string Label { get; }
}
