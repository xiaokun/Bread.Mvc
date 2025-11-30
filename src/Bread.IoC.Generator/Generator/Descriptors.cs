using Microsoft.CodeAnalysis;

namespace Bread.Ioc.Generator;

public class Descriptors
{
    public static readonly DiagnosticDescriptor ClassIsNotPartial = new(
        "ZI001",
        "ZeroContainer has to be a partial class",
        "The {0} ia not partial class. It is essential to enable source generation.",
        "ZeroIoc",
        DiagnosticSeverity.Error,
        true);

    public static readonly DiagnosticDescriptor BootstrapIsNotOverrided = new(
        "ZI002",
        "ZeroContainer does not override the Bootstrap method",
        "The {0} does not override the Bootstrap method. Override the Bootstrap method to enable source generation.",
        "ZeroIoc",
        DiagnosticSeverity.Error,
        true);


    public static readonly DiagnosticDescriptor StatementsNotAllowed = new(
        "ZI004",
        "The Bootstrap method does not allow statements",
        "The Bootstrap method does not allow statements. Use only method calls from the IZeroIoCContainerBootstrapper.",
        "ZeroIoc",
        DiagnosticSeverity.Error,
        true);

    public static readonly DiagnosticDescriptor MultipleTypeRegistrationsNotAllowed = new(
        "ZI005",
        "The multiple type registrations are not allowed",
        "The multiple type registrations are not allowed",
        "ZeroIoc",
        DiagnosticSeverity.Error,
        true);

    public static readonly DiagnosticDescriptor OnlyOneConstructorWithArgumentAllowed = new(
        "ZI006",
        "Only one constructor with argument allowed",
        "Only one constructor with argument allowed",
        "ZeroIoc",
        DiagnosticSeverity.Error,
        true);


    public static readonly DiagnosticDescriptor InitBySourceGeneratorNotAllowed = new(
       "ZI007",
       "InitBySourceGenerator not allowed by user",
       "InitBySourceGenerator not allowed by user",
       "ZeroIoc",
       DiagnosticSeverity.Error,
       true);

    public static readonly DiagnosticDescriptor ConstructorNotInvokeBase = new(
       "ZI007",
       "Constructors in class which sub from Controller should invoke base constructor",
       "Constructors in class which sub from Controller should invoke base constructor",
       "ZeroIoc",
       DiagnosticSeverity.Error,
       true);
}