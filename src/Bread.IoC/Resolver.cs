namespace Bread.Ioc;

public interface IResolver : IDisposable
{
    object Resolve();
}

public interface ICreator<T>
{
    T Create();
}

public sealed class GenericResolver<TCreator, TType> : IResolver where TCreator : struct, ICreator<TType>
{
    private object @object = new object();
    private object? _cache;
    private bool _disposed;
    private Func<object> _resolve;

    public GenericResolver()
    {
        _cache = null;
        _disposed = false;
        _resolve = ResolveInternal;
    }

    public object Resolve()
    {
        return _resolve();
    }

    private object ResolveInternal()
    {
        lock (@object) {
            if (_cache != null) {
                return _cache;
            }

            var creator = default(TCreator);
            _cache = creator.Create();
            if(_cache == null) {
                throw new InvalidOperationException($"Creator of type {typeof(TCreator).FullName} returned null for type {typeof(TType).FullName}.");
            }
            _resolve = () => _cache;
            return _cache;
        }
    }

    public void Dispose()
    {
        if (_disposed) {
            throw new ObjectDisposedException("Instance resolver was disposed. It may happen because the scope was disposed.");
        }

        if (_cache != null && _cache is IDisposable disposable) {
            _disposed = true;
            disposable.Dispose();
        }
    }
}

public sealed class InstanceResolver : IResolver
{
    private readonly Func<object> _activator;
    private object? _cache = null;
    private bool _disposed = false;
    private Func<object> _resolve;

    public InstanceResolver(Func<object> activator)
    {
        _activator = activator;
        _resolve = ResolveInternal;
    }

    public object Resolve()
    {
        return _resolve();
    }

    private object ResolveInternal()
    {
        lock (_activator) {
            if (_cache != null) {
                return _cache;
            }

            _cache = _activator();
            if (_cache == null) {
                throw new InvalidOperationException($"activator returned null for instance");
            }
            _resolve = () => _cache;
            return _cache;
        }
    }

    public void Dispose()
    {
        if (_disposed) {
            throw new ObjectDisposedException("Instance resolver was disposed. It may happen because the scope was disposed.");
        }

        if (_cache != null && _cache is IDisposable disposable) {
            _disposed = true;
            disposable.Dispose();
        }
    }
}