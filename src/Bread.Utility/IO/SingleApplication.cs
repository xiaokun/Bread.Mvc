namespace Bread.Utility;

public class SingleApplication : IDisposable
{
    public static SingleApplication Instance { get; private set; } = new SingleApplication();

    protected Mutex? _mutex = null;
    private bool disposedValue = false;

    private SingleApplication()
    {
    }

    public bool CheckRunning(Guid id)
    {
       return CheckRunning(id.ToString());
    }

    public bool CheckRunning(string id)
    {
        if (_mutex != null) {
            return false;
        }

        try {
            var mutextId = $"Global\\{{{id}}}";
            var mutex = new Mutex(true, mutextId, out bool canCreate);
            //Log.Info($"create app instance mutex : {mutextId}:{canCreate}");
            Log.Flush();

            if (canCreate) {
                _mutex = mutex;
            }
            else {
                mutex?.Dispose();
            }

            return !canCreate;
        }
        catch (Exception) {
            return true;
        }
    }


    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue) {
            if (disposing) {
            }

            _mutex?.ReleaseMutex();
            _mutex?.Dispose();
            disposedValue = true;
        }
    }

    ~SingleApplication()
    {
        Dispose(disposing: false);
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
