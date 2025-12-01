# Bread.Ioc.Generator

`Bread.Ioc.Generator` is a Source Generator for the `Bread.Ioc` library. It simplifies dependency registration by automatically generating code at compile time, ensuring a seamless and efficient development experience.

## Features

- **Automatic Dependency Registration**: Detects and registers dependencies in IoC containers automatically.
- **Compile-Time Validation**: Ensures correctness of dependency registration during compilation.
- **Lightweight and Fast**: Optimized for minimal overhead during the build process.
- **Native AOT Compatibility**: Fully supports .NET Native AOT scenarios.
- **Customizable**: Allows developers to extend and customize the generated code.

## Installation

You can install `Bread.Ioc.Generator` via NuGet:

```
dotnet add package Bread.Ioc.Generator
```

## Limitations

- **Bread.Ioc Dependency**: `Bread.Ioc.Generator` is designed to work exclusively with the `Bread.Ioc` library.
- **Singleton Only**: The generator assumes all dependencies are registered as singletons.

## License

This project is licensed under the [MIT License](https://opensource.org/licenses/MIT).

## Repository

For more information, visit the [GitHub repository](https://gitee.com/rizo/bread-mvc).

---

Start using `Bread.Ioc.Generator` to simplify your dependency management today!