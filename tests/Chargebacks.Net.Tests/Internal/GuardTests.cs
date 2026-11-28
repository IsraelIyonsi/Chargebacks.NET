using Chargebacks.Internal;

namespace Chargebacks.Tests.Internal;

public class GuardTests
{
    [Theory]
    [InlineData("10.4")]
    [InlineData("F10")]
    [InlineData("UA01")]
    public void RequireCode_accepts_valid(string code) => Assert.Equal(code, Guard.RequireCode(code));

    [Fact]
    public void RequireCode_rejects_null() => Assert.Throws<ArgumentNullException>(() => Guard.RequireCode(null));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("10\n4")]
    [InlineData("10\t4")]
    [InlineData("10\u00004")]
    [InlineData("\u007f")]
    [InlineData("caf\u00e9")]
    public void RequireCode_rejects_empty_and_control_characters(string code) =>
        Assert.Throws<ArgumentException>(() => Guard.RequireCode(code));

    [Fact]
    public void RequireCode_enforces_max_length()
    {
        Assert.Equal(Constants.MaxCodeLength, Guard.RequireCode(new string('A', Constants.MaxCodeLength)).Length);
        Assert.Throws<ArgumentException>(() => Guard.RequireCode(new string('A', Constants.MaxCodeLength + 1)));
    }

    [Fact]
    public void RequireTitle_enforces_text_rules()
    {
        Assert.Equal("Late Presentment", Guard.RequireTitle("Late Presentment"));
        Assert.Throws<ArgumentNullException>(() => Guard.RequireTitle(null));
        Assert.Throws<ArgumentException>(() => Guard.RequireTitle(" "));
        Assert.Throws<ArgumentException>(() => Guard.RequireTitle("a\nb"));
        Assert.Throws<ArgumentException>(() => Guard.RequireTitle(new string('x', Constants.MaxTitleLength + 1)));
    }

    [Fact]
    public void RequireDefined_rejects_undefined_enums()
    {
        Assert.Equal(CardNetwork.Visa, Guard.RequireDefined(CardNetwork.Visa));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.RequireDefined((CardNetwork)99));
    }
}
