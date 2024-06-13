using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Platform.Storage;

namespace Bread.Mvc.Avalonia;

public static class AvaloniaHelper
{
    public static T? FindAncestor<T>(this StyledElement control) where T : AvaloniaObject
    {
        var target = control;

        while (target != null) {
            if (target is T t) {
                return t;
            }

            if (target.Parent == null) {
                return null;
            }

            target = target.Parent;
        }

        return null;
    }

    public static bool HasAncestor(this StyledElement control, StyledElement parent)
    {
        var target = control;

        while (target != null) {
            if (target == control) {
                return true;
            }

            if (target.Parent == null) {
                return false;
            }

            target = target.Parent;
        }

        return false;
    }

    /// <summary>
    /// 切换元素的Classes 
    /// </summary>
    /// <param name="se">UI元素</param>
    /// <param name="add">需要新增的Class</param>
    /// <param name="remove">需要移除的Class</param>
    public static void ToggleClasses(this StyledElement se, string add, params string[] removes)
    {
        foreach (var remove in removes) {
            if (string.IsNullOrWhiteSpace(remove)) continue;
            if (se.Classes.Contains(remove)) {
                se.Classes.Remove(remove);
            }
        }
        if (se.Classes.Contains(add) == false) {
            se.Classes.Add(add);
        }
    }


    public static Color FindColor(this Control ctr, string key)
    {
        if (Application.Current!.TryFindResource(key, out object? value)) {
            if (value is not null && value is Color color) {
                return color;
            }
        }
        throw new KeyNotFoundException(key);
    }

    public static SolidColorBrush FindBrush(this Control ctr, string key)
    {

        if (Application.Current!.TryFindResource(key, out object? value)) {
            if (value is not null && value is SolidColorBrush brush) {
                return brush;
            }
        }
        throw new KeyNotFoundException(key);
    }

    public static T FindResource<T>(this Control ctr, string rawUri) where T : class
    {
        if (rawUri.StartsWith("avares://") == false) {
            throw new ArgumentException("rawUri must start with avares://");
        }

        var asset = AssetLoader.Open(new Uri(rawUri));
        if (asset == null) throw new EntryPointNotFoundException(rawUri);
        var obj = Activator.CreateInstance(typeof(T), asset);
        if (obj == null) throw new Exception($"Create instance({nameof(T)}) is failed.");
        var t = obj as T;
        if (t == null) throw new Exception($"instance to {nameof(T)} failed");
        return t;
    }

    private static bool PenIsVisible(IPen? pen)
    {
        return pen?.Brush != null && pen.Thickness > 0;
    }

    public static void DrawRectangle(this DrawingContext dc, IBrush? brush, IPen? pen, Rect rect,
        double radiusTopLeft, double radiusTopRight, double radiusBottomRight, double radiusBottomLeft,
       BoxShadows boxShadows = default)
    {
        if (brush == null && !PenIsVisible(pen)) {
            return;
        }

        var max = Math.Max(rect.Width, rect.Height) / 2;
        radiusTopLeft = Math.Min(radiusTopLeft, max);
        radiusTopRight = Math.Min(radiusTopRight, max);
        radiusBottomRight = Math.Min(radiusBottomRight, max);
        radiusBottomLeft = Math.Min(radiusBottomLeft, max);

        dc.DrawRectangle(brush, pen,
            new RoundedRect(rect, radiusTopLeft, radiusTopRight, radiusBottomRight, radiusBottomLeft),
            boxShadows);
    }

    public static FormattedText CreateFormattedText(this Control control, string content, IBrush brush)
    {
        var typeface = new Typeface(control.GetValue(TextBlock.FontFamilyProperty),
                control.GetValue(TextBlock.FontStyleProperty),
                control.GetValue(TextBlock.FontWeightProperty));
        var size = control.GetValue(TextBlock.FontSizeProperty);
        return new FormattedText(content, Thread.CurrentThread.CurrentCulture, FlowDirection.LeftToRight, typeface, size, brush);
    }

    public static FormattedText CreateFormattedText(this Control control, string content, IBrush brush, double fontsize)
    {
        var typeface = new Typeface(control.GetValue(TextBlock.FontFamilyProperty),
                control.GetValue(TextBlock.FontStyleProperty),
                control.GetValue(TextBlock.FontWeightProperty));
        return new FormattedText(content, Thread.CurrentThread.CurrentCulture, FlowDirection.LeftToRight, typeface, fontsize, brush);
    }


    public static async Task<string> OpenFile(this TopLevel top, string caption, bool allowMultiple, string filter, params string[] exts)
    {
        var options = new FilePickerOpenOptions() {
            Title = caption,
            AllowMultiple = allowMultiple,
            FileTypeFilter = [new FilePickerFileType(filter) {
                Patterns = exts
            }]
        };

        try {
            var files = await top.StorageProvider.OpenFilePickerAsync(options);
            if (files.Count == 0) return string.Empty;

            var path = files[0].TryGetLocalPath();
            if (path == null) return string.Empty;

            return path;
        }
        catch (Exception ex) {
            Log.Exception(ex);
            return string.Empty;
        }
    }


    public static Task<string> OpenFile(this Visual v, string caption, bool allowMultiple, string filter, params string[] exts)
    {
        var win = TopLevel.GetTopLevel(v);
        if (win == null) return Task.FromResult(string.Empty);
        return OpenFile(win, caption, allowMultiple, filter, exts);
    }
}
