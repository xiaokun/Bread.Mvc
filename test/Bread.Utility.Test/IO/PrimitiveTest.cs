namespace Bread.Utility.Test.IO;

public class PointDParsableTest
{
    [Fact]
    public void Parse_ValidInput_ReturnsCorrectPoint()
    {
        var result = PointD.Parse("(1.5, 2.5)", null);
        Assert.Equal(1.5, result.X);
        Assert.Equal(2.5, result.Y);
    }

    [Fact]
    public void Parse_NegativeValues_ReturnsCorrectPoint()
    {
        var result = PointD.Parse("(-3.14, -2.71)", null);
        Assert.Equal(-3.14, result.X);
        Assert.Equal(-2.71, result.Y);
    }

    [Fact]
    public void Parse_WithSpaces_ReturnsCorrectPoint()
    {
        var result = PointD.Parse("  ( 1.0 , 2.0 )  ", null);
        Assert.Equal(1.0, result.X);
        Assert.Equal(2.0, result.Y);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1.0, 2.0")]
    [InlineData("(1.0)")]
    [InlineData("(abc, 2.0)")]
    [InlineData("(1.0, xyz)")]
    public void Parse_InvalidInput_ThrowsFormatException(string? input)
    {
        Assert.Throws<FormatException>(() => PointD.Parse(input!, null));
    }

    [Fact]
    public void TryParse_ValidInput_ReturnsTrueAndResult()
    {
        var success = PointD.TryParse("(10.5, 20.5)", null, out var result);
        Assert.True(success);
        Assert.Equal(10.5, result.X);
        Assert.Equal(20.5, result.Y);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("(1.0)")]
    [InlineData("no parens")]
    [InlineData("(a, b)")]
    public void TryParse_InvalidInput_ReturnsFalse(string? input)
    {
        var success = PointD.TryParse(input, null, out var result);
        Assert.False(success);
        Assert.Equal(default, result);
    }

    [Fact]
    public void Parse_RoundTrip_MatchesOriginal()
    {
        var original = new PointD(3.14159, 2.71828);
        var str = original.ToString();
        var parsed = PointD.Parse(str, null);
        Assert.Equal(original.X, parsed.X, 5);
        Assert.Equal(original.Y, parsed.Y, 5);
    }
}

public class PointNParsableTest
{
    [Fact]
    public void Parse_ValidInput_ReturnsCorrectPoint()
    {
        var result = PointN.Parse("(10, 20)", null);
        Assert.Equal(10, result.X);
        Assert.Equal(20, result.Y);
    }

    [Fact]
    public void Parse_NegativeValues_ReturnsCorrectPoint()
    {
        var result = PointN.Parse("(-5, -10)", null);
        Assert.Equal(-5, result.X);
        Assert.Equal(-10, result.Y);
    }

    [Fact]
    public void Parse_WithSpaces_ReturnsCorrectPoint()
    {
        var result = PointN.Parse("  ( 1 , 2 )  ", null);
        Assert.Equal(1, result.X);
        Assert.Equal(2, result.Y);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("10, 20")]
    [InlineData("(10)")]
    [InlineData("(abc, 20)")]
    [InlineData("(10, xyz)")]
    [InlineData("(1.5, 2.5)")]
    public void Parse_InvalidInput_ThrowsFormatException(string? input)
    {
        Assert.Throws<FormatException>(() => PointN.Parse(input!, null));
    }

    [Fact]
    public void TryParse_ValidInput_ReturnsTrueAndResult()
    {
        var success = PointN.TryParse("(100, 200)", null, out var result);
        Assert.True(success);
        Assert.Equal(100, result.X);
        Assert.Equal(200, result.Y);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("(10)")]
    [InlineData("no parens")]
    [InlineData("(a, b)")]
    public void TryParse_InvalidInput_ReturnsFalse(string? input)
    {
        var success = PointN.TryParse(input, null, out var result);
        Assert.False(success);
        Assert.Equal(default, result);
    }

    [Fact]
    public void Parse_RoundTrip_MatchesOriginal()
    {
        var original = new PointN(42, -7);
        var str = original.ToString();
        var parsed = PointN.Parse(str, null);
        Assert.Equal(original.X, parsed.X);
        Assert.Equal(original.Y, parsed.Y);
    }
}

public class SizeDParsableTest
{
    [Fact]
    public void Parse_ValidInput_ReturnsCorrectSize()
    {
        var result = SizeD.Parse("(100.5, 200.5)", null);
        Assert.Equal(100.5, result.Width);
        Assert.Equal(200.5, result.Height);
    }

    [Fact]
    public void Parse_ZeroValues_ReturnsEmpty()
    {
        var result = SizeD.Parse("(0, 0)", null);
        Assert.Equal(0.0, result.Width);
        Assert.Equal(0.0, result.Height);
    }

    [Fact]
    public void Parse_WithSpaces_ReturnsCorrectSize()
    {
        var result = SizeD.Parse("  ( 1.5 , 2.5 )  ", null);
        Assert.Equal(1.5, result.Width);
        Assert.Equal(2.5, result.Height);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("100.0, 200.0")]
    [InlineData("(100.0)")]
    [InlineData("(abc, 200.0)")]
    [InlineData("(100.0, xyz)")]
    public void Parse_InvalidInput_ThrowsFormatException(string? input)
    {
        Assert.Throws<FormatException>(() => SizeD.Parse(input!, null));
    }

    [Fact]
    public void TryParse_ValidInput_ReturnsTrueAndResult()
    {
        var success = SizeD.TryParse("(50.25, 75.75)", null, out var result);
        Assert.True(success);
        Assert.Equal(50.25, result.Width);
        Assert.Equal(75.75, result.Height);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("(1.0)")]
    [InlineData("no parens")]
    [InlineData("(a, b)")]
    public void TryParse_InvalidInput_ReturnsFalse(string? input)
    {
        var success = SizeD.TryParse(input, null, out var result);
        Assert.False(success);
        Assert.Equal(default, result);
    }

    [Fact]
    public void Parse_RoundTrip_MatchesOriginal()
    {
        var original = new SizeD(1920.0, 1080.0);
        var str = original.ToString();
        var parsed = SizeD.Parse(str, null);
        Assert.Equal(original.Width, parsed.Width, 5);
        Assert.Equal(original.Height, parsed.Height, 5);
    }
}

public class SizeNParsableTest
{
    [Fact]
    public void Parse_ValidInput_ReturnsCorrectSize()
    {
        var result = SizeN.Parse("(1920, 1080)", null);
        Assert.Equal(1920, result.Width);
        Assert.Equal(1080, result.Height);
    }

    [Fact]
    public void Parse_ZeroValues_ReturnsEmpty()
    {
        var result = SizeN.Parse("(0, 0)", null);
        Assert.Equal(0, result.Width);
        Assert.Equal(0, result.Height);
    }

    [Fact]
    public void Parse_WithSpaces_ReturnsCorrectSize()
    {
        var result = SizeN.Parse("  ( 100 , 200 )  ", null);
        Assert.Equal(100, result.Width);
        Assert.Equal(200, result.Height);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1920, 1080")]
    [InlineData("(1920)")]
    [InlineData("(abc, 1080)")]
    [InlineData("(1920, xyz)")]
    [InlineData("(1.5, 2.5)")]
    public void Parse_InvalidInput_ThrowsFormatException(string? input)
    {
        Assert.Throws<FormatException>(() => SizeN.Parse(input!, null));
    }

    [Fact]
    public void TryParse_ValidInput_ReturnsTrueAndResult()
    {
        var success = SizeN.TryParse("(800, 600)", null, out var result);
        Assert.True(success);
        Assert.Equal(800, result.Width);
        Assert.Equal(600, result.Height);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("(100)")]
    [InlineData("no parens")]
    [InlineData("(a, b)")]
    public void TryParse_InvalidInput_ReturnsFalse(string? input)
    {
        var success = SizeN.TryParse(input, null, out var result);
        Assert.False(success);
        Assert.Equal(default, result);
    }

    [Fact]
    public void Parse_RoundTrip_MatchesOriginal()
    {
        var original = new SizeN(1920, 1080);
        var str = original.ToString();
        var parsed = SizeN.Parse(str, null);
        Assert.Equal(original.Width, parsed.Width);
        Assert.Equal(original.Height, parsed.Height);
    }
}
