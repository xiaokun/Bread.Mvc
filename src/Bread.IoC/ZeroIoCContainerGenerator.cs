using System;
using Microsoft.CodeAnalysis;

namespace Bread.IoC;

[Generator]
public class ZeroIoCContainerGenerator : ISourceGenerator
{
    public void Initialize(GeneratorInitializationContext context)
    {
        context.RegisterForSyntaxNotifications(() => new ZeroIoCDeclarationReceiver());
    }

    public void Execute(GeneratorExecutionContext context)
    {
        throw new NotImplementedException();
    }
}
