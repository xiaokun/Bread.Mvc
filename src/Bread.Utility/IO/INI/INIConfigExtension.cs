using System.Text;

namespace Bread.Utility;

public static class INIConfigExtension
{
    private const string KeyValueSeperator = "|#|";

    public static void Load(this INIConfig config, string group, string key, Action<bool> action)
    {
        var content = config[group, key];

        try {
            if (string.IsNullOrWhiteSpace(content)) return;
            if (bool.TryParse(content, out bool result)) {
                action(result);
            }
            else {
                Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type bool failed.");
            }
        }
        catch (Exception ex) {
            Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type bool failed.");
            Log.Exception(ex);
        }
    }


    public static void Load(this INIConfig config, string group, string key, out bool value)
    {
        value = false;
        var content = config[group, key];

        try {
            if (string.IsNullOrWhiteSpace(content)) return;
            if (bool.TryParse(content, out bool result)) {
                value = result;
            }
            else {
                Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type bool failed.");
            }
        }
        catch (Exception ex) {
            Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type bool failed.");
            Log.Exception(ex);
        }
    }


    public static void Load(this INIConfig config, string group, string key, Action<string> action)
    {
        var content = config[group, key];

        try {
            if (string.IsNullOrWhiteSpace(content)) {
                action(string.Empty);
            }
            else {
                action(content);
            }
        }
        catch (Exception ex) {
            Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type string failed.");
            Log.Exception(ex);
        }
    }

    public static void Load(this INIConfig config, string group, string key, out string value)
    {
        var content = config[group, key];

        try {
            if (string.IsNullOrWhiteSpace(content)) {
                value = string.Empty;
            }
            else {
                value = content;
            }
        }
        catch (Exception ex) {
            Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type string failed.");
            Log.Exception(ex);
        }
        value = string.Empty;
    }

    public static void Save(this INIConfig config, string group, string key, string? value)
    {
        if(string.IsNullOrWhiteSpace(group)) throw new ArgumentNullException(nameof(group));
        if(string.IsNullOrWhiteSpace(key)) throw new ArgumentNullException(nameof(key));
        if (group.EndsWith("Model")) group = group[0..^5];
        config[group, key] = value ?? string.Empty;
    }

    public static void Load<T>(this INIConfig config, string group, string key, Action<T> action,
        IFormatProvider? format = null) where T : IParsable<T>
    {
        var content = config[group, key];

        try {
            if (string.IsNullOrWhiteSpace(content)) return;
            if (T.TryParse(content, format, out T? result)) {
                action(result);
            }
            else {
                Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type {nameof(T)} failed.");
            }
        }
        catch (Exception ex) {
            Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type {nameof(T)} failed.");
            Log.Exception(ex);
        }
    }

    public static void Load<T>(this INIConfig config, string group, string key, out T value,
       IFormatProvider? format = null) where T : IParsable<T>
    {
        var content = config[group, key];

        try {
            if (string.IsNullOrWhiteSpace(content)) {
                value = default!;
            }
            else if (T.TryParse(content, format, out T? result)) {
                value = result;
            }
            else {
                value = default!;
                Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type {nameof(T)} failed.");
            }
        }
        catch (Exception ex) {
            value = default!;
            Log.Error($"convert value {content ?? "null"} from [{group}]:{key} to type {nameof(T)} failed.");
            Log.Exception(ex);
        }
    }

    /// <summary>
    /// parser (x1,y1)|(x2,y2)|(x3,y3)|(x4,y4) into point[4]
    /// </summary>
    /// <param name="strValue"></param>
    /// <param name="action"></param>
    public static void Load(this INIConfig config, string group, string key, Action<PointD[]> action)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        var strValue = string.IsNullOrEmpty(group) ? config[key] : config[group, key];
        if (string.IsNullOrWhiteSpace(strValue)) return;

        if (strValue.Length < 23) goto error;

        string[] values = strValue.Split('|');
        if (values == null || values.Length != 4) goto error;

        PointD[] points = new PointD[4];

        try {
            for (int i = 0; i < 4; i++) {
                var str = values[i].TrimStart('(').TrimEnd(')').Split(',');
                if (str.Length != 2) goto error;
                if (float.TryParse(str[0], out float x)) {
                    if (float.TryParse(str[1], out float y)) {
                        points[i] = new PointD(x, y);
                        continue;
                    }
                }
                goto error;
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
            goto error;
        }

        action(points);
        return;

error:
        throw new InvalidProgramException($"未能正确解析ini文件中的 Rectangle 类型参数: {strValue}");
    }

    #region List

    public static List<string> LoadList(this INIConfig config, string group)
    {
        var result = new List<string>();

        try {
            var cnt = config[group, "Count"];
            if (int.TryParse(cnt, out var count) == false) {
                return result;
            }

            for (int i = 0; i < count; i++) {
                var content = config[group, i.ToString()];
                if (string.IsNullOrWhiteSpace(content)) continue;
                result.Add(content);
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }

        return result;
    }


    public static List<T> LoadList<T>(this INIConfig config, string group, IFormatProvider? valueFormat = null) where T : IParsable<T>
    {
        var result = new List<T>();

        try {
            var cnt = config[group, "Count"];
            if (int.TryParse(cnt, out var count) == false) {
                return result;
            }

            for (int i = 0; i < count; i++) {
                var content = config[group, i.ToString()];
                if (string.IsNullOrWhiteSpace(content)) continue;

                if (T.TryParse(content, valueFormat, out T? item)) {
                    result.Add(item);
                }
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }

        return result;
    }

    /// <summary>
    /// 将序列使用序号保存，用于比较复杂的自定义数据类型
    /// </summary>
    public static void SaveList<T>(this INIConfig config, string group, IList<T> list) where T : notnull
    {
        config.Clear(group);

        int count = list.Count;
        config[group, "Count"] = count.ToString();
        if (count == 0) return;

        for (int i = 0; i < count; i++) {
            var item = list[i];
            if (item == null) continue;
            config[group, i.ToString()] = item.ToString();
        }
    }


    /// <summary>
    /// 导入使用','分隔的序列
    /// </summary>
    public static void LoadListArray<T>(this INIConfig config, List<T> list, string group, string name, IFormatProvider? valueFormat = null) where T : IParsable<T>
    {
        list.Clear();

        var ps = config[group, name];
        if (string.IsNullOrWhiteSpace(ps)) {
            return;
        }

        var splits = ps.Split(',', StringSplitOptions.RemoveEmptyEntries);
        foreach (var value in splits) {
            if (T.TryParse(value, valueFormat, out var v)) {
                list.Add(v);
            }
        }
    }

    /// <summary>
    /// 将序列保存到配置，使用','分隔
    /// </summary>
    public static void SaveListArray<T>(this INIConfig config, List<T> list, string group, string name) where T : IParsable<T>
    {
        if (list.Count == 0) {
            config[group, name] = string.Empty;
        }
        else {
            var ps = new StringBuilder(100);
            foreach (var value in list) {
                ps.Append(value.ToString());
                ps.Append(',');
            }

            config[group, name] = ps.ToString().TrimEnd(',');
        }
    }

    #endregion

    #region Dictionary


    public static void LoadDictionary(this INIConfig config, string group, Dictionary<string, string> dics)
    {
        try {
            dics.Clear();
            if (int.TryParse(config[group, "Count"], out var count) == false) {
                return;
            }

            for (int i = 0; i < count; i++) {
                var text = config[group, i.ToString()];
                if (string.IsNullOrWhiteSpace(text)) continue;
                var splits = text.Split(KeyValueSeperator);
                if (splits.Length != 2) continue;

                if (string.IsNullOrWhiteSpace(splits[0]) == false &&
                    string.IsNullOrWhiteSpace(splits[1]) == false) {
                    if (dics.ContainsKey(splits[0]))
                        dics[splits[0]] = splits[1];
                    else {
                        dics.Add(splits[0], splits[1]);
                    }
                }
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }

    public static void LoadDictionary<V>(this INIConfig config, string group, Dictionary<string, V> dics,
        IFormatProvider? valueFormat = null) where V : IParsable<V>
    {
        try {
            dics.Clear();

            if (int.TryParse(config[group, "Count"], out var count) == false) {
                return;
            }

            for (int i = 0; i < count; i++) {
                var text = config[group, i.ToString()];
                if (string.IsNullOrWhiteSpace(text)) continue;
                var splits = text.Split(KeyValueSeperator);
                if (splits.Length != 2) continue;

                if (string.IsNullOrWhiteSpace(splits[0]) == false &&
                    string.IsNullOrWhiteSpace(splits[1]) == false) {
                    if (V.TryParse(splits[1], valueFormat, out var data)) {
                        if (dics.ContainsKey(splits[0]))
                            dics[splits[0]] = data;
                        else {
                            dics.Add(splits[0], data);
                        }
                    }
                }
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }

    public static void LoadDictionary<K>(this INIConfig config, string group, Dictionary<K, string> dics,
         IFormatProvider? keyFormat = null) where K : IParsable<K>
    {
        try {
            dics.Clear();
            if (int.TryParse(config[group, "Count"], out var count) == false) {
                return;
            }

            for (int i = 0; i < count; i++) {
                var text = config[group, i.ToString()];
                if (string.IsNullOrWhiteSpace(text)) continue;
                var splits = text.Split(KeyValueSeperator);
                if (splits.Length != 2) continue;

                if (K.TryParse(splits[0], keyFormat, out var key)) {
                    if (string.IsNullOrEmpty(splits[1]) == false) {
                        if (dics.ContainsKey(key))
                            dics[key] = splits[1];
                        else {
                            dics.Add(key, splits[1]);
                        }
                    }
                }
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }

    public static void LoadDictionary<K, V>(this INIConfig config, string group, Dictionary<K, V> dics,
        IFormatProvider? keyFormat = null, IFormatProvider? valueFormat = null)
        where K : IParsable<K>
        where V : IParsable<V>
    {
        try {
            dics.Clear();

            if (int.TryParse(config[group, "Count"], out var count) == false) {
                return;
            }

            for (int i = 0; i < count; i++) {
                var text = config[group, i.ToString()];
                if (string.IsNullOrWhiteSpace(text)) continue;
                var splits = text.Split(KeyValueSeperator);
                if (splits.Length != 2) continue;

                if (string.IsNullOrWhiteSpace(splits[0]) == false &&
                    string.IsNullOrWhiteSpace(splits[1]) == false) {
                    if (K.TryParse(splits[0], keyFormat, out var key) == false) {
                        return;
                    }

                    if (V.TryParse(splits[1], valueFormat, out var value) == false) {
                        return;
                    }

                    if (dics.ContainsKey(key))
                        dics[key] = value;
                    else {
                        dics.Add(key, value);
                    }
                }
            }
        }
        catch (Exception ex) {
            Log.Exception(ex);
        }
    }

    public static void SaveDictionary<K, V>(this INIConfig config, string group, Dictionary<K, V> dics)
         where K : notnull
         where V : notnull
    {
        config.Clear(group);

        int count = dics.Count;
        config[group, "Count"] = count.ToString();

        if (count == 0) return;

        int index = 0;
        foreach (var item in dics) {
            config[group, index.ToString()] = $"{item.Key.ToString()}{KeyValueSeperator}{item.Value.ToString()}";
            index++;
        }
    }



    #endregion

}
