namespace Bread.Ioc;

/// <summary>
/// cannot be resolved by IoC container
/// </summary>
public interface IHiddenInIoC { }

/// <summary>
/// Represents a contract for an auto-generated instance of a type.
/// </summary>
/// <remarks>This interface is typically used as a marker or base for types that are dynamically created  or
/// resolved at runtime. Implementing this interface indicates that the type is intended  to be instantiated
/// automatically by a dependency injection container or a similar mechanism.</remarks>
public interface IAutoInstance { }

/// <summary>
/// Mock methods for registering dependencies used only by Bread.IoC SourceGenerator.
/// </summary>
public interface IBootstrapper
{
    void Regist<TImplementation>();
    void Regist<TImplementation>(TImplementation impl);
    void Regist<TInterface, TImplementation>();
}

public abstract class IoCContainer
{
    internal protected readonly Dictionary<Type, IResolver> Resolvers = new();

    protected abstract void Bootstrap(IBootstrapper ioc);

    // used by SourceGenerator
    internal protected virtual void InitBySourceGenerator() { }
}


public static class IoC
{
    private static readonly Dictionary<Type, IResolver> Resolvers = new();

    public static void Init(params IoCContainer[] containers)
    {
        foreach (var c in containers) {
            c.InitBySourceGenerator();
            foreach (var resolver in c.Resolvers) {
                if (Resolvers.ContainsKey(resolver.Key)) {
                    Resolvers.Remove(resolver.Key);
                    Resolvers.Add(resolver.Key, resolver.Value);
                }
                else {
                    Resolvers.Add(resolver.Key, resolver.Value);
                }
            }
        }

        foreach (var type in Resolvers.Keys) {
            if (type.GetInterfaces().Any(static x => x == typeof(IAutoInstance))) {
                var value = Resolvers[type];
                _ = value.Resolve();
            }
        }
    }

    public static T Get<T>() where T : class
    {
        var t = typeof(T);
        if (t.IsInstanceOfType(typeof(IHiddenInIoC))) {
            throw new InvalidProgramException("Hidden object can't resolve by IoC container");
        }

        if (Resolvers.TryGetValue(t, out var entry)) {
            var o = entry.Resolve() as T;
            if (o != null) {
                return o;
            }
        }

        throw new ServiceIsNotRegistered($"Type {t.FullName} is missing in resolver.");
    }


    static bool _isDisposed = false;

    public static void Dispose()
    {
        if (_isDisposed) return;
        _isDisposed = true;

        foreach (var resolver in Resolvers) {
            resolver.Value.Dispose();
        }

        Resolvers.Clear();
    }
}


public class ServiceIsNotRegistered : Exception
{
    public ServiceIsNotRegistered(string message)
        : base(message)
    {

    }
}
