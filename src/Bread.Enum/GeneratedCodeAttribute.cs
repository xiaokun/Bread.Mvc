namespace Bread.Enum;

/// <summary>
/// Applied by source generators to indicate generated output.
/// </summary>
[global::System.AttributeUsage(
    global::System.AttributeTargets.Class |
    global::System.AttributeTargets.Struct |
    global::System.AttributeTargets.Enum |
    global::System.AttributeTargets.Interface |
    global::System.AttributeTargets.Method |
    global::System.AttributeTargets.Property,
    AllowMultiple = false,
    Inherited = false)]
public sealed class GeneratedCodeAttribute : global::System.Attribute
{
    public GeneratedCodeAttribute(string generator, string version)
    {
        Generator = generator;
        Version = version;
    }

    public string Generator { get; }

    public string Version { get; }
}
