using Bread.Ioc;

namespace Bread.Mvc;

/// <summary>
/// 弹出提示信息，自动消失，可弹出多个
/// </summary>
public interface IAlertBox
{
    void ShowInfo(string msg, string title = "消息", string id = "",
             TimeSpan? expirationTime = null, Action? onClick = null, Action? onClose = null);

    void ShowSuccess(string msg, string title = "成功", string id = "",
       TimeSpan? expirationTime = null, Action? onClick = null, Action? onClose = null);

    void ShowWarning(string msg, string title = "警告", string id = "",
       TimeSpan? expirationTime = null, Action? onClick = null, Action? onClose = null);

    void ShowError(string msg, string title = "错误", string id = "",
       TimeSpan? expirationTime = null, Action? onClick = null, Action? onClose = null);

    /// <summary>
    /// 关闭标记为 id 的 AlertBox
    /// </summary>
    /// <param name="id"></param>
    void Close(string id);
}


public class AlertBox
{
    public static AlertBox Show { get; } = new AlertBox();

    IAlertBox? _box = null;

    private AlertBox()
    {
        try { _box = IoC.Get<IAlertBox>(); } catch { }
    }

    public void Info(string msg, string title = "消息", string id = "", TimeSpan? time = null,
        Action? onClick = null, Action? onClose = null)
    {
        _box?.ShowInfo(msg, title, id, time ?? TimeSpan.FromSeconds(3), onClick, onClose);
    }

    public void Success(string msg, string title = "成功", string id = "", TimeSpan? time = null,
        Action? onClick = null, Action? onClose = null)
    {
        _box?.ShowSuccess(msg, title, id, time ?? TimeSpan.FromSeconds(3), onClick, onClose);
    }

    public void Warning(string msg, string title = "警告", string id = "", TimeSpan? time = null,
        Action? onClick = null, Action? onClose = null)
    {
        _box?.ShowWarning(msg, title, id, time ?? TimeSpan.FromSeconds(5), onClick, onClose);
    }

    public void Error(string msg, string title = "错误", string id = "", TimeSpan? time = null,
        Action? onClick = null, Action? onClose = null)
    {
        _box?.ShowError(msg, title, id, time ?? TimeSpan.FromMinutes(1), onClick, onClose);
    }

    public void Close(string id)
    {
        _box?.Close(id);
    }
}
