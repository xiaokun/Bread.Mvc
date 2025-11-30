namespace Bread.IoC;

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

    private object ResolveInternal()
    {
        lock (@object) {
            if (_cache != null) {
                return _cache;
            }

            var creator = default(TCreator);
            _cache = creator.Create();
            _resolve = () => _cache;
            return _cache;
        }
    }
}

public sealed class InstanceResolver : IResolver
{
    private readonly Func<object> _activator;
    private object _cache;
    private bool _disposed;
    private Func<object> _resolve;

    public InstanceResolver(Func<object> activator)
    {
        _activator = activator;
        _cache = null;
        _disposed = false;

        _resolve = ResolveInternal;
    }

    public object Resolve()
    {
        return _resolve();
    }


    public IResolver Duplicate()
    {
        return new InstanceResolver(_activator);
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

    private object ResolveInternal()
    {
        lock (_activator) {
            if (_cache != null) {
                return _cache;
            }

            _cache = _activator();
            _resolve = GetCached;
            return _cache;
        }
    }

    private object GetCached()
    {
        return _cache;
    }
}