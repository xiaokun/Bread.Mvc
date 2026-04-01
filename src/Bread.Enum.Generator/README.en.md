# Bread.Enum (Source Generator Guide)

`Bread.Enum` is a Source Generator based enum enhancement library:

- Mark enums with `[BreadEnum]`
- Generate AOT-friendly enum access code at compile time
- Use a unified public API via `BreadEnum` and extension methods

> Note: The public API uses `Label` / `GetLabels` / `TryFromLabel` naming.

## When to use

- Native AOT / trimming scenarios where you want fewer reflection-heavy enum calls
- A single, consistent enum API for names, labels, parsing, and defined checks
- UI/display text binding for enum fields

## Installation

Install **one package** only:

- `Bread.Enum`

`Bread.Enum.Core` is pulled in automatically as a dependency, and the Source Generator is loaded automatically as well.

## Quick start

```csharp
using Bread.Enum;

[BreadEnum]
public enum LogLevel
{
    [Label("Trace")]
    Trace = 0,

    [Label("Debug")]
    Debug = 1,

    [Label("Info")]
    Info = 2,

    [Label("Warning")]
    Warn = 3,

    [Label("Error")]
    Error = 4,
}
```

## API overview

### `BreadEnum` static methods

- `TEnum[] GetValues<TEnum>()`
- `string[] GetNames<TEnum>()`
- `string[] GetLabels<TEnum>()`
- `bool IsDefined<TEnum>(int value)`
- `bool TryParse<TEnum>(string? text, out TEnum value, bool ignoreCase = false)`
- `bool TryFromLabel<TEnum>(string? text, out TEnum value, bool ignoreCase = false)`

### Extension methods

- `string ToName<TEnum>(this TEnum value)`
- `string ToLabel<TEnum>(this TEnum value)`

## Usage examples

### 1) Get values, names, labels

```csharp
var values = BreadEnum.GetValues<LogLevel>();
var names = BreadEnum.GetNames<LogLevel>();
var labels = BreadEnum.GetLabels<LogLevel>();
```

### 2) IsDefined checks

```csharp
var ok2 = BreadEnum.IsDefined<LogLevel>(3);   // true
var ok3 = BreadEnum.IsDefined<LogLevel>(99);  // false
```

### 3) Parse by enum name

```csharp
if (BreadEnum.TryParse<LogLevel>("warn", out var level, ignoreCase: true))
{
    // level == LogLevel.Warn
}
```

### 4) Parse by label text

```csharp
if (BreadEnum.TryFromLabel<LogLevel>("Warning", out var level))
{
    // level == LogLevel.Warn
}
```

### 5) Extension methods

```csharp
var level = LogLevel.Warn;
var name = level.ToName();   // "Warn"
var text = level.ToLabel();  // "Warning"
```

## `LabelAttribute` behavior

- Allowed on enum fields (`AttributeTargets.Field`)
- Supports multiple attributes on the same enum member (`AllowMultiple = true`)
- If multiple `[Label]` attributes exist on one member, **only the last one is used**
- If no `[Label]` is present, it falls back to the enum member name

Example:

```csharp
[BreadEnum]
public enum Status
{
    [Label("Draft")]
    [Label("ReadyToSubmit")]
    Draft = 0,
}

// Draft.ToLabel() == "ReadyToSubmit"
```

## Generated code model

After `[BreadEnum]` is applied, compile-time generated code includes:

1. Per-enum internal helper classes (`internal`, implementation detail)
2. Unified dispatcher API (`BreadEnum`) + extension methods (`ToName()` / `ToLabel()`)

So application code uses a consistent API and does not need to know helper type names.

## FAQ

### Q1: Why is no generated code showing up?

Check:

- `[BreadEnum]` is present on your enum
- The project is compiled successfully
- `Bread.Enum` package is installed
- The enum source is included in compilation (not excluded by conditions)

### Q2: Does `TryFromLabel` fall back to enum name parsing?

No. `TryFromLabel` matches label text only.
Use `TryParse` for enum-name parsing.


## Minimal complete sample

```csharp
using Bread.Enum;

[BreadEnum]
public enum Fruits
{
    [Label("Apple")]
    Apple = 1,

    [Label("Banana")]
    Banana = 2,
}

var values = BreadEnum.GetValues<Fruits>();
var names = BreadEnum.GetNames<Fruits>();
var labels = BreadEnum.GetLabels<Fruits>();

var okByName = BreadEnum.TryParse<Fruits>("Apple", out var f1);
var okByLabel = BreadEnum.TryFromLabel<Fruits>("Banana", out var f2);

var name = Fruits.Apple.ToName();
var label = Fruits.Apple.ToLabel();
```
