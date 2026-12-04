using TabGen.StringUtils;

public class StringExtensionsTests
{
    [Fact]
    public void Truncate_ShortensLongStrings() =>
        Assert.Equal("Hel...", "Hello world".Truncate(3));

    [Fact]
    public void IsBlank_DetectsWhitespace() =>
        Assert.True("   ".IsBlank());
}