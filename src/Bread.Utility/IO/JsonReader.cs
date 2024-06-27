using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;

namespace Bread.Utility.IO;

file class JsonNode
{
    public string Name { get; set; }

    public int Index { get; set; }

    public int Depth { get; set; }

    public bool IsArray => Index >= 0;

    public JsonNode(string name, int index, int depth)
    {
        Name = name;
        Index = index;
        Depth = depth;
    }
}

public static class JsonReader
{
    /// <summary>
    /// 使用 JsonPath 读取 json 文本中特定的项<br/>
    /// 仅支持 . 和 [] 操作符
    /// </summary>
    /// <param name="json">json 文本</param>
    /// <param name="jsonpath">json-path</param>
    /// <returns></returns>
    public static string ReadString(string json, string jsonPath)
    {
        if (jsonPath.Length == 0)
            return string.Empty;

        var pathes = jsonPath.TrimStart('$').Split('.', StringSplitOptions.RemoveEmptyEntries);
        if (pathes.Length == 0)
            return string.Empty;

        // parse json path to path nodes queue
        int index = 1; // path depth
        var nodes = new Queue<JsonNode>();
        foreach (var path in pathes) {
            var splits = path.Split('[', ']');
            if (splits.Length == 1) {
                nodes.Enqueue(new(splits[0], -1, index));
            }
            else if (splits.Length == 2) {
                if (int.TryParse(splits[1], out var v)) {
                    index++; // 数组级数加1
                    nodes.Enqueue(new(splits[1], v, index));
                }
            }
            index++;
        }

        var bytes = Encoding.UTF8.GetBytes(json).AsSpan();
        var parser = new Utf8JsonReader(bytes, new JsonReaderOptions { MaxDepth = index + 1 });

        index = -1;
        foreach (var node in nodes) {
            var i = index;
            if (node.IsArray) {
                index = node.Index;
            }
            if (i != -1) {
                node.Index = i;
                index = -1;
            }
        }


        index = -1;
        bool matched = false;
        JsonNode target = nodes.Peek();

        while (parser.Read()) {
            switch (parser.TokenType) {
                case JsonTokenType.StartObject:

                    break;
                case JsonTokenType.StartArray:
                    index = 0;
                    break;

                case JsonTokenType.PropertyName:
                    if (target.Name == parser.GetString()) {
                        if (target.Depth == parser.CurrentDepth) {



                            _ = nodes.Dequeue();
                            if (nodes.Count > 0) {
                                target = nodes.Peek();
                            }
                            else {
                                matched = true;
                            }
                        }
                    }
                    break;
                case JsonTokenType.String:
                    if (matched) {
                        if (target.IsArray) {
                            if (target.Index == index) {
                                return parser.GetString() ?? string.Empty;
                            }
                            index++;
                        }
                        else {
                            return parser.GetString() ?? string.Empty;
                        }
                    }
                    break;
                case JsonTokenType.Number:
                case JsonTokenType.True:
                case JsonTokenType.False:
                    if (matched) {
                        throw new InvalidDataException("call other function for valid data type");
                    }
                    break;
            }
        }

        return string.Empty;
    }
}
