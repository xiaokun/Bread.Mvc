using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Bread.Utility;

namespace Bread.Mvc.Avalonia;

public class DeviceComboBox : ComboBox
{
    protected override Type StyleKeyOverride => typeof(ComboBox);

    public DeviceComboBox() : base()
    {
        Loaded += DeviceComboBox_Loaded;
    }

    bool _isLoaded = false;
    private void DeviceComboBox_Loaded(object? sender, RoutedEventArgs e)
    {
        SelectionChanged += OnvifComboBox_SelectionChanged;
        _isLoaded = true;
    }

    Model? _model = null;
    PropertyInfo? _mp = null;

    Model? _data = null;
    PropertyInfo? _dp = null;

    Func<string?, Task<string?>>? _editNewValue;

    bool _enableSelectChange = true;

    public void BindModel<D, M>(D data, Expression<Func<D, ReadOnlyCollection<Device>>> dexp,
        M model, Expression<Func<M, string>> mexp, Func<string?, Task<string?>>? editNewValue = null)
        where D : Model
        where M : Model
    {
        _model = model;
        _mp = (PropertyInfo)((MemberExpression)mexp.Body).Member;
        _model.Watch(OnModelChanged, _mp.Name);

        _data = data;
        _dp = (PropertyInfo)((MemberExpression)dexp.Body).Member;
        _data.Watch(OnDataChanged, _dp.Name);

        _editNewValue = editNewValue;
    }

    void OnModelChanged()
    {
        if (_mp == null) return;

        _enableSelectChange = false;
        try {
            var val = _mp.GetValue(_model) as string;
            if (val == null) return;

            int num = 0;
            bool found = false;
            foreach (var item in Items) {
                if (item == null) {
                    num++;
                    continue;
                }

                if (item is ListItemNode<string> node) {
                    if (node.Value == null) {
                        num++;
                        continue;
                    }

                    if (node.Value.Equals(val)) {
                        found = true;
                        break;
                    }
                } else if (item.Equals(val)) {
                    found = true;
                    break;
                }

                num++;
            }

            if (found) {
                if(SelectedIndex != num) {
                    SelectedIndex = num;
                }
            } else {
                SelectedIndex = -1;
                PlaceholderText = val;
            }
        } catch (Exception ex) {
            Log.Exception(ex);
        } finally {
            _enableSelectChange = true;
        }
    }


    void OnDataChanged()
    {
        if (_dp == null || _data == null) return;
        if (_mp == null || _model == null) return;

        _enableSelectChange = false;
        try {

            var list = _dp.GetValue(_data) as ReadOnlyCollection<Device>;
            if (list == null) return;

            var val = _mp.GetValue(_model) as string;
            if (val == null) return;

            Items.Clear();
            Items.Add(Device.Empty);
            Items.Add(new Device { Title = "自定义" });

            int index = -1;
            Device? selectedItem = null;

            for (int i = 0; i < list.Count; i++) {
                var item = list[i];
                Items.Add(item);
                if (item.Value == val) {
                    index = i + 2;
                    selectedItem = item;
                }
            }

            if (index == -1 || string.IsNullOrWhiteSpace(val)) {
                SelectedIndex = -1;
                PlaceholderText = val;
            } else {
                SelectedIndex = index;
            }
        } finally {
            _enableSelectChange = true;
        }
    }


    private async void OnvifComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_isLoaded == false) return;
        if (_enableSelectChange == false) return;
        if (_dp == null || _data == null) return;
        if (_mp == null || _model == null) return;
        if (SelectedIndex == -1) return;

        var val = _mp.GetValue(_model) as string;

        if (SelectedIndex == 0) {
            _mp.SetValue(_model, string.Empty);
            return;
        }

        if (SelectedIndex == 1) {
            if (_editNewValue != null) {
                var newVal = await _editNewValue(val);
                if (newVal != null && newVal != val) {
                    _mp.SetValue(_model, newVal ?? string.Empty);
                    PlaceholderText = newVal ?? string.Empty;
                    SelectedIndex = -1;
                    return;
                }
            }
            OnModelChanged();
            return;
        }

        var item = this.SelectedItem as Device;
        if (item == null) return;
        if (item.Value == val) return;

        _mp.SetValue(_model, item.Value);
    }
}
