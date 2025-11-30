# Bread.IoC

`Bread.IoC` is a lightweight and flexible Inversion of Control (IoC) container designed for .NET applications. It provides a simple and efficient way to manage dependencies and supports advanced features like source generation for automatic dependency registration.

## Features

- **Lightweight and Fast**: Optimized for performance and minimal overhead.
- **Source Generator Support**: Automatically generates dependency registration code at compile time.
- **Native AOT Compatibility**: Fully supports .NET Native AOT scenarios.
- **Flexible API**: Provides an intuitive API for registering and resolving dependencies.
- **Command Pattern Support**: Ensures initialization logic is executed via the `OnInitialize` method in controllers.

## Design Reference

`Bread.IoC` is inspired by the design and implementation of [ZeroIoC](https://github.com/byme8/ZeroIoC). Special thanks to the contributors of ZeroIoC for their innovative ideas.

## Limitations

- **Singleton Only**: `Bread.IoC` only supports the Singleton lifecycle for dependencies. It does not support Scoped or Transient lifecycles.

## Installation

You can install `Bread.IoC` via NuGet:

```
dotnet add package Bread.IoC
```

## Getting Started

### 1. Define Your Dependencies

Create your classes and mark them for IoC registration:

```
using Bread.IoC;

public class MyService : IAutoInstance
{ 
	public void DoWork() 
	{ 
		Console.WriteLine("Work done!"); 
	} 
}

```


### 2. Create an IoC Container

Inherit from `IoCContainer` and define your dependencies in the `Bootstrap` method:

```
using Bread.IoC;

public class MyIoCContainer : IoCContainer
{ 
	protected override void Bootstrap(IBootstrapper ioc) 
	{
		ioc.Regist<MyService>(); 
	}
}
```


### 3. Initialize the IoC Container

Initialize the container in your application entry point:

```
using Bread.IoC;
class Program
{ 
	static void Main(string[] args) 
	{
		IoC.Init(new MyIoCContainer());
		var service = IoC.Get<MyService>();
		service.DoWork();
	}
}
```


### 4. Use Controllers with `OnInitialize`

Controllers automatically invoke the `OnInitialize` method to ensure proper initialization:

```
using Bread.Mvc;

public class MyController : Controller 
{ 
	protected override void OnInitialize() 
	{ 
		Console.WriteLine("Controller initialized!"); 
	} 
}

```


## Advanced Features

### Source Generator

`Bread.IoC` includes a Source Generator that automatically detects and registers dependencies. To enable this feature, reference the `Bread.IoC.Generator` project as an analyzer in your `.csproj` file:

```
<ProjectReference Include="..\Bread.IoC.Generator\Bread.IoC.Generator.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
```

### Native AOT Support

`Bread.IoC` is fully compatible with .NET Native AOT, making it ideal for high-performance scenarios.


## License

This project is licensed under the [MIT License](https://opensource.org/licenses/MIT).

## Repository

For more information, visit the [GitHub repository](https://gitee.com/rizo/bread-mvc).

---

Start building fast and efficient .NET applications with `Bread.IoC` today!
