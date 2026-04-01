# Bread.Enum

**You should not reference `Bread.Enum.Core` directly. Use `Bread.Enum` instead.**

`Bread.Enum` provides public attributes/contracts for enum AOT source generation.

## Quick start

1. Reference `Bread.Enum`, not this `Bread.Enum.Core`.
3. Mark enum types with `[BreadEnum]`.
4. Use unified static API: `BreadEnum`.

## Example

```csharp
using Bread.Enum;

[BreadEnum]
public enum LogLevel
{
    [Label("信息")]
    Trace,
    Debug,
    Info,
    Warn,
    Error
}

var names = BreadEnum.GetNames<LogLevel>();
var labels = BreadEnum.GetLabels<LogLevel>();
var ok = BreadEnum.TryParse("warn", out LogLevel level, ignoreCase: true);
var byName = level.ToName();
var byLabel = level.ToLabel();
var fromLabel = BreadEnum.TryFromLabel<LogLevel>("信息", out var parsed);
```
