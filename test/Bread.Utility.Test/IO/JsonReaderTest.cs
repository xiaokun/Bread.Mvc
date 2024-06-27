using Bread.Utility.IO;

namespace Bread.Utility.Test;

public class JsonReaderTest
{
    string Json;

    public JsonReaderTest()
    {
        Json = File.ReadAllText("simple.json");
    }

    [Fact]
    public void TestReadString()
    {
        var data = JsonReader.ReadString(Json, "$.postTitle");
        Assert.Equal("Programming", data);

        data = JsonReader.ReadString(Json, "$.address[0].street");
        Assert.Equal("tanxi", data);

        data = JsonReader.ReadString(Json, "$.address[1].street");
        Assert.Equal("nanjing", data);

        data = JsonReader.ReadString(Json, "$.address[0].menmber[3]");
        Assert.Equal("2222", data);

        data = JsonReader.ReadString(Json, "$.address[1].menmber[3]");
        Assert.Equal("777", data);

        data = JsonReader.ReadString(Json, "$.tags[1]");
        Assert.Equal("JSON API", data);
    }

    [Fact]
    public void ReadBool()
    {
        var data = JsonReader.ReadBool(Json, "$.isoriginal");
        Assert.True(data);

        data = JsonReader.ReadBool(Json, "$.address[1].other.debug");
        Assert.False(data);

        data = JsonReader.ReadBool(Json, "$.address[0].other.debug");
        Assert.True(data);

        data = JsonReader.ReadBool(Json, "$.address[1].other.debug");
        Assert.False(data);

        data = JsonReader.ReadBool(Json, "$.address[0].checked[4]");
        Assert.True(data);

        data = JsonReader.ReadBool(Json, "$.address[1].checked[4]");
        Assert.False(data);
    }
}