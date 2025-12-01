using Microsoft.CodeAnalysis;

namespace Bread.Ioc.Generator;

public class Descriptors
{
    public static readonly DiagnosticDescriptor ClassIsNotPartial = new(
        "ZI001",
        "IoCContainer has to be a partial class",
        "The {0} ia not partial class. It is essential to enable source generation.",
        "Bread.Ioc",
        DiagnosticSeverity.Error,
        true);

    public static readonly DiagnosticDescriptor BootstrapIsNotOverrided = new(
        "ZI002",
        "IoCContainer does not override the Bootstrap method",
        "The {0} does not override the Bootstrap method. Override the Bootstrap method to enable source generation.",
        "Bread.Ioc",
        DiagnosticSeverity.Error,
        true);


    public static readonly DiagnosticDescriptor StatementsNotAllowed = new(
        "ZI003",
        "The Bootstrap method does not allow statements",
        "The Bootstrap method does not allow statements. Use only method calls from the IZeroIoCContainerBootstrapper.",
        "Bread.Ioc",
        DiagnosticSeverity.Error,
        true);


    public static readonly DiagnosticDescriptor InitBySourceGeneratorNotAllowed = new(
       "ZI004",
       "InitBySourceGenerator not allowed by user",
       "InitBySourceGenerator not allowed by user",
       "Bread.Ioc",
       DiagnosticSeverity.Error,
       true);

    public static readonly DiagnosticDescriptor ConstructorNotInvokeBase = new DiagnosticDescriptor(
       id: "ZI005",
       title: "Controller constructor must call base constructor",
       messageFormat: "The constructor of '{0}' must call the base constructor to ensure OnInitialize is invoked",
       category: "Bread.Ioc",
       defaultSeverity: DiagnosticSeverity.Error,
       isEnabledByDefault: true);
}