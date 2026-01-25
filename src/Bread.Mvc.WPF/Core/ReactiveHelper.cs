using System.Linq.Expressions;
using System.Reflection;
using System.Windows.Controls;
using Bread.Utility;
using CheckBox = System.Windows.Controls.CheckBox;
using ComboBox = System.Windows.Controls.ComboBox;
using TextBox = System.Windows.Controls.TextBox;

namespace Bread.Mvc.WPF;

public static class ReactiveHelper
{
    /// <summary>
    /// TextBox Bind to Model's T property
    /// </summary>
    /// <typeparam name="M">Model type</typeparam>
    /// <typeparam name="T">Property type</typeparam>
    /// <param name="box">TextBox</param>
    /// <param name="m">Model</param>
    /// <param name="exp">property</param>
    public static void Bind<M, P>(this TextBox box, M m, Expression<Func<M, P>> exp, string? format = null)
        where M : Model
        where P : IParsable<P>
    {
        var property = (PropertyInfo)((MemberExpression)exp.Body).Member;

        m.Watch(() => {
            try {
                var obj = (P?)property.GetValue(m);
                if (obj == null) return;

                var text = string.IsNullOrWhiteSpace(format) ? obj.ToString() : string.Format(format, obj);
                if (box.Text == text) return;
                box.Text = text;
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        }, property.Name);

        box.TextChanged += (s, e) => {
            try {
                var text = box.Text;
                if (string.IsNullOrEmpty(text)) {
                    property.SetValue(m, default(P));
                    return;
                }

                if (P.TryParse(text, null, out var obj)) {
                    property.SetValue(m, obj);
                }
                ;
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };
    }

    /// <summary>
    /// TextBox Bind to Model's T property
    /// </summary>
    public static void BindTo<M>(this TextBox box, M m, Expression<Func<M, string>> exp, string? format = null) where M : Model
    {
        var property = (PropertyInfo)((MemberExpression)exp.Body).Member;

        m.Watch(() => {
            try {
                var obj = (string?)property.GetValue(m);
                if (obj == null) return;

                var text = string.IsNullOrWhiteSpace(format) ? obj.ToString() : string.Format(format, obj);
                if (box.Text == text) return;
                box.Text = text;
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        }, property.Name);

        box.TextChanged += (s, e) => {
            try {
                var text = box.Text;
                if (string.IsNullOrWhiteSpace(text)) {
                    property.SetValue(m, string.Empty);
                    return;
                }
                property.SetValue(m, text);
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };
    }

    /// <summary>
    /// SwitchButton Bind to Model's bool property
    /// </summary>
    /// <typeparam name="M"></typeparam>
    /// <param name="btn"></param>
    /// <param name="m"></param>
    /// <param name="exp">property</param>
    public static void Bind<M>(this SwitchButton btn, M m, Expression<Func<M, bool>> exp) where M : Model
    {
        var propertyInfo = (PropertyInfo)((MemberExpression)exp.Body).Member;

        m.Watch(() => {
            try {
                var value = (bool?)propertyInfo.GetValue(m);
                if (value == btn.IsChecked) return;
                btn.IsChecked = value;
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        }, propertyInfo.Name);

        btn.OnSwitched += () => {
            try {
                var isChecked = btn.IsChecked == true;
                propertyInfo.SetValue(m, isChecked);
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };
    }

    /// <summary>
    /// CheckBox Bind to Model's bool property
    /// </summary>
    /// <typeparam name="M"></typeparam>
    /// <param name="btn"></param>
    /// <param name="m"></param>
    /// <param name="exp">property</param>
    public static void Bind<M>(this CheckBox box, M m, Expression<Func<M, bool>> exp) where M : Model
    {
        var propertyInfo = (PropertyInfo)((MemberExpression)exp.Body).Member;

        m.Watch(() => {
            try {
                var value = (bool?)propertyInfo.GetValue(m);
                if (value == box.IsChecked) return;
                box.IsChecked = value;
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        }, propertyInfo.Name);

        box.Checked += (o, s) => {
            try {
                var isChecked = box.IsChecked == true;
                propertyInfo.SetValue(m, isChecked);
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };

        box.Unchecked += (o, s) => {
            try {
                var isChecked = box.IsChecked == true;
                propertyInfo.SetValue(m, isChecked);
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };
    }

    /// <summary>
    /// Slider Bind to Model's double property
    /// </summary>
    /// <typeparam name="M"></typeparam>
    /// <param name="btn"></param>
    /// <param name="m"></param>
    /// <param name="exp">property</param>
    public static void Bind<M>(this Slider slider, M m, Expression<Func<M, double>> exp)
        where M : Model
    {
        var propertyInfo = (PropertyInfo)((MemberExpression)exp.Body).Member;

        m.Watch(() => {
            try {
                var value = (double?)propertyInfo.GetValue(m);
                if (value == null) return;
                if (Math.Abs(slider.Value - value.Value) < 0.001) return;
                slider.Value = value.Value;
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        }, propertyInfo.Name);

        slider.ValueChanged += (s, e) => {
            try {
                var value = (double?)propertyInfo.GetValue(m);
                if (value == null) return;
                if (Math.Abs(slider.Value - value.Value) < 0.001) return;
                propertyInfo.SetValue(m, slider.Value);
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };
    }


    /// <summary>
    /// SelectedButton Bind to Model's bool property
    /// </summary>
    /// <typeparam name="M"></typeparam>
    /// <param name="btn"></param>
    /// <param name="m"></param>
    /// <param name="exp">property</param>
    public static void Bind<M>(this Button btn, M m, Expression<Func<M, bool>> exp) where M : Model
    {
        var propertyInfo = (PropertyInfo)((MemberExpression)exp.Body).Member;

        m.Watch(() => {
            try {
                var value = (bool?)propertyInfo.GetValue(m);
                if (value == null) return;
                if (value == btn.IsChecked) return;
                btn.IsChecked = value.Value;
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        }, propertyInfo.Name);


        btn.Checked += () => {
            try {
                propertyInfo.SetValue(m, btn.IsChecked);
            }
            catch (Exception ex) {
                Log.Exception(ex);
            }
        };
    }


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
    /// ComboBox Bind to Model's  property
    /// </summary>
    /// <typeparam name="M"></typeparam>
    /// <param name="btn"></param>
    /// <param name="m"></param>
    /// <param name="propertyName"></param>
    public static void Bind<M, T>(this ComboBox box, M m, Expression<Func<M, T>> exp) where M : Model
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
