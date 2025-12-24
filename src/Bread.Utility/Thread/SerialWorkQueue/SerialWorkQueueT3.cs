using System.Collections.Concurrent;

namespace Bread.Utility;

/// <summary>
/// 串行任务队列泛型版本<br/>
/// 任务在单线程中按添加顺序依次执行
/// </summary>
public class SerialWorkQueue<T1, T2, T3> : IDisposable
{
    /// <summary>
    /// 睡眠时间
    /// </summary>
    public int SleepTime { get; set; } = 40;

    public bool IsStarted => _isStarted;

    public bool FilterOutDuplicatedWork { get; set; } = false;

    ConcurrentQueue<SerialWorkQueueAction> _tasks;
    ConcurrentQueue<SerialWorkQueueAction> _topTasks;

    bool _isStarted = false;
    bool _isStopRequestd = false;
    string _moduleName;

    AutoResetEvent _waitEvent = new AutoResetEvent(false);
    AutoResetEvent _cancelEvent = new AutoResetEvent(false);
    private bool disposedValue;

    /// <summary>
    /// SerialTaskQueue 构造函数
    /// </summary>
    /// <param name="moduleName">模块名称，用于输出日志</param>
    /// <param name="sleepTime">空闲时循环等待时间，单位毫秒</param>
    public SerialWorkQueue(string? moduleName = null)
    {
        _moduleName = moduleName.IfBlank(String.Empty);
        _tasks = new ConcurrentQueue<SerialWorkQueueAction>();
        _topTasks = new ConcurrentQueue<SerialWorkQueueAction>();
    }

    public void Start()
    {
        if (_isStarted) return;
        _isStopRequestd = false;
        _isStarted = true;
        ThreadPool.QueueUserWorkItem(new WaitCallback(MainThread));
    }

    public void Stop(int timeout = 1000)
    {
        if (!_isStarted) return;
        _isStarted = false;

        try {
            _isStopRequestd = true;
            var success = _cancelEvent.WaitOne(timeout);
            if (success == false) {
                Log.Error($"{nameof(SerialWorkQueue)}:{_moduleName} stop timeout", "[UTL]");
            }
            _topTasks.Clear();
            _tasks.Clear();
            Log.Info($"{nameof(SerialWorkQueue)}:{_moduleName} stopped", "[UTL]");
        }
        catch (Exception ex) {
            Log.Error(ex.ToString());
        }
    }

    /// <summary>
    /// 插入一个任务到队列末尾
    /// </summary>
    /// <param name="task"></param>
    /// <param name="name"></param>
    public void QueueTask(Action<T1, T2, T3> task, T1 p1, T2 p2, T3 p3, string? name = null)
    {
        if (!_isStarted || _isStopRequestd) return;
        _tasks.Enqueue(new(name, task, p1, p2, p3));
        _waitEvent.Set();
    }

    /// <summary>
    /// 插入一个任务到队列开头，优先执行插队的任务
    /// </summary>
    /// <param name="task"></param>
    /// <param name="name"></param>
    public void InsertTask(Action<T1, T2, T3> task, T1 p1, T2 p2, T3 p3, string? name = null)
    {
        if (!_isStarted || _isStopRequestd) return;
        _topTasks.Enqueue(new(name, task, p1, p2, p3));
        _waitEvent.Set();
    }

    private void MainThread(object? o)
    {
        try {
            while (true) {
                if (_isStopRequestd) {
                    _cancelEvent.Set();
                    return;
                }

                while (_topTasks.TryDequeue(out SerialWorkQueueAction? toptask)) {
                    DoWork(toptask, _topTasks);
                    continue;
                }

                while (_tasks.TryDequeue(out SerialWorkQueueAction? task)) {
                    DoWork(task, _tasks);
                    continue;
                }

                _waitEvent.WaitOne(SleepTime);
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }

    private void DoWork(SerialWorkQueueAction task, ConcurrentQueue<SerialWorkQueueAction> filterTarget)
    {
        if (FilterOutDuplicatedWork) {
            if (string.IsNullOrEmpty(task.Name) == false) {
                foreach (var t in filterTarget) {
                    if (string.IsNullOrEmpty(t.Name)) continue;
                    if (t.Name == task.Name) {
                        return;
                    }
                }
            }
        }

        try {
            task.Action(task.Parameter1, task.Parameter2, task.Parameter3);
        }
        catch (Exception ex) {
            Log.Error($"action in {task.Name ?? String.Empty} failed: {ex.Message}");
            Log.Exception(ex);
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue) {
            Stop();
            disposedValue = true;
        }
    }

    ~SerialWorkQueue()
    {
        Dispose(disposing: false);
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    private class SerialWorkQueueAction
    {
        public string? Name { get; private set; } = null;

        public Action<T1, T2, T3> Action { get; private set; }

        public T1 Parameter1 { get; private set; }

        public T2 Parameter2 { get; private set; }

        public T3 Parameter3 { get; private set; }

        public SerialWorkQueueAction(string? name, Action<T1, T2, T3> action, T1 p1, T2 p2, T3 parameter3)
        {
            Name = name;
            Action = action;
            Parameter1 = p1;
            Parameter2 = p2;
            Parameter3 = parameter3;
        }
    }
}
