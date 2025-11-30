using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Bread.Ioc.Generator;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class ControllerAnalyzer : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor ConstructorNotInvokeBase = new DiagnosticDescriptor(
        id: "IOC001",
        title: "Controller constructor must call base constructor",
        messageFormat: "The constructor of '{0}' must call the base constructor to ensure OnInitialize is invoked.",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        => ImmutableArray.Create(ConstructorNotInvokeBase);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterSyntaxNodeAction(AnalyzeConstructor, SyntaxKind.ConstructorDeclaration);
    }

    private static void AnalyzeConstructor(SyntaxNodeAnalysisContext context)
    {
        if(context.Node is not ConstructorDeclarationSyntax constructor)
            return;

        // Get the containing class
        var classSymbol = context.SemanticModel.GetDeclaredSymbol(constructor.Parent!) as INamedTypeSymbol;
        if (classSymbol == null)
            return;

        // Check if the class inherits from Controller
        var baseType = classSymbol.BaseType;
        if (baseType == null || baseType.ToDisplayString() != "Bread.Mvc.Controller")
            return;

        // Check if the constructor explicitly calls :base()
        var initializer = constructor.Initializer;
        if (initializer == null || initializer.Kind() != SyntaxKind.BaseConstructorInitializer) {
            // Report a diagnostic if :base() is not called
            var diagnostic = Diagnostic.Create(ConstructorNotInvokeBase, constructor.GetLocation(), classSymbol.Name);
            context.ReportDiagnostic(diagnostic);
        }
    }
}