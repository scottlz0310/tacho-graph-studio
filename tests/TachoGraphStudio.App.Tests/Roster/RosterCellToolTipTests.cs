using TachoGraphStudio.App.Roster;

namespace TachoGraphStudio.App.Tests.Roster;

public sealed class RosterCellToolTipTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("\t\r\n", null)]
    [InlineData("除雪トラック", "除雪トラック")]
    [InlineData("WA100-8", "WA100-8")]
    public void Format_ReturnsNullForEmptyOrWhitespaceAndOriginalTextOtherwise(string? input, string? expected)
    {
        Assert.Equal(expected, RosterCellToolTip.Format(input));
    }
}
