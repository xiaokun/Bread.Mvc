using System.Linq.Expressions;
using System.Reflection;
using Avalonia.Controls;
using Bread.Utility;

namespace Bread.Mvc.Avalonia;

public static class ComboBoxReactiveHelper
{
    public static void InitBy<T>(this ComboBox box, IEnumerable<T> values, IEnumerable<string> titles) where T : Enum
    {
        var count = values.Count();
        if (count <= 0) return;
        var list = new List<ListItemNode<T>>();
        using (var e1 = titles.GetEnumerator())
        using (var e2 = values.GetEnumerator())
            while (e1.MoveNext() && e2.MoveNext()) {
                list.Add(new(e1.Current, e2.Current));
            }
        box.ItemsSource = list;
    }

    /// <summary>
    /// ComboBox Bind to Model's property
    /// </summary>
    public static void BindTo<M, T>(this ComboBox box, M m, Expression<Func<M, T>> exp) where M : Model
    {
        var p = (PropertyInfo)((MemberExpression)exp.Body).Member;

        m.Watch(() => {
            try {
                var value = (T?)p.GetValue(m);
                if (value == null) return;

                var index = 0;
                foreach (var item in box!.Items!) {
                    if (item is ListItemNode<T> mode) {
                        if (mode.Value == null) return;
                        if (mode.Value.Equals(value)) {
                            break;
                        }
                    }
                    else {
                        if (item != null && item.Equals(value))
                            break;
                    }
                    index++;
                }

                if (box.SelectedIndex != index) {
                    box.SelectedIndex = index;
                }
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        }, p.Name);

        box.SelectionChanged += (s, e) => {
            try {
                if (box.SelectedIndex == -1) return;
                var item = box.SelectedItem;
                if (item == null) return;

                var value = (T?)p.GetValue(m);
                if (item is ListItemNode<T> mode) {
                    if (mode.Value == null) return;
                    if (mode.Value.Equals(value)) {
                        return;
                    }
                    p.SetValue(m, mode.Value);
                }
                else {
                    if (item.Equals(value)) return;
                    p.SetValue(m, item);
                }
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };
    }
}
