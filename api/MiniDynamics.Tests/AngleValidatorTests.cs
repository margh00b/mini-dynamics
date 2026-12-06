using System.Globalization;
using Xunit;

public class AngleValidatorTests
{
    [Theory]
    [InlineData("0.0", true)]
    [InlineData("3.1", true)]
    [InlineData("10.0", true)]
    [InlineData("-0.1", false)]
    [InlineData("10.1", false)]
    [InlineData("3.15", false)]
    public void IsValid_ReturnsExpected(string angle, bool expected)
    {
        var value = decimal.Parse(angle, CultureInfo.InvariantCulture);
        Assert.Equal(expected, AngleValidator.IsValid(value));
    }
}