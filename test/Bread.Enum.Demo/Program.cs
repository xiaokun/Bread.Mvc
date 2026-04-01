namespace Bread.Enum.Demo;

[BreadEnum]
public enum LogLevel
{
    [Label("追踪")]
    Trace = 0,
    [Label("调试")]
    Debug = 1,
    [Label("信息")]
    Info = 2,
    [Label("警告")]
    Warn = 3,
    [Label("错误")]
    Error = 4,
}

internal static class Program
{
    private static void Main()
    {
        var values = BreadEnum.GetValues<LogLevel>();
        var names = BreadEnum.GetNames<LogLevel>();
        var labels = BreadEnum.GetLabels<LogLevel>();

        if (values.Length != 5 || names.Length != 5 || labels.Length != 5)
        {
            throw new InvalidOperationException("Generated GetValues/GetNames/GetLabels failed.");
        }

        if (!BreadEnum.TryParse("warn", out LogLevel level, ignoreCase: true) || level != LogLevel.Warn)
        {
            throw new InvalidOperationException("Generated TryParse failed.");
        }

        if (!BreadEnum.IsDefined<LogLevel>(3))
        {
            throw new InvalidOperationException("Generated IsDefined failed.");
        }

        if (!BreadEnum.TryFromLabel<LogLevel>("警告", out var fromLabel) || fromLabel != LogLevel.Warn)
        {
            throw new InvalidOperationException("Generated TryFromLabel failed.");
        }

        var byNameExtension = level.ToName();
        var byLabelExtension = level.ToLabel();
        Console.WriteLine($"OK: {byNameExtension} / {byLabelExtension} ({(int)level})");
    }
}
