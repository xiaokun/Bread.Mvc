using Bread.Ioc;

namespace Bread.Mvc;

public abstract class Controller : IAutoInstance, IHiddenInIoC
{
    public Controller()
    {
        OnInitialize();
    }

    /// <summary>
    /// Used for Command pattern initialization
    /// </summary>
    protected abstract void OnInitialize();
}
