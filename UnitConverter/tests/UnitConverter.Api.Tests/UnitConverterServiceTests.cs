using UnitConverter.Api.Models;
using UnitConverter.Api.Services;
using Xunit;

namespace UnitConverter.Api.Tests;

public class UnitConverterServiceTests
{
    private readonly IUnitConverterService _sut = new UnitConverterService();

    [Theory]
    [InlineData("meter", "foot", 1, 3.28084)]
    [InlineData("kilometer", "meter", 1, 1000)]
    [InlineData("mile", "kilometer", 1, 1.609344)]
    public void Convert_Length_ReturnsExpectedResult(string from, string to, double input, double expected)
    {
        var result = _sut.Convert(ConversionCategory.Length, from, to, input);

        Assert.Equal(expected, result, precision: 4);
    }

    [Theory]
    [InlineData("celsius", "fahrenheit", 0, 32)]
    [InlineData("celsius", "fahrenheit", 100, 212)]
    [InlineData("fahrenheit", "celsius", 32, 0)]
    [InlineData("celsius", "kelvin", 0, 273.15)]
    [InlineData("kelvin", "celsius", 0, -273.15)]
    public void Convert_Temperature_ReturnsExpectedResult(string from, string to, double input, double expected)
    {
        var result = _sut.Convert(ConversionCategory.Temperature, from, to, input);

        Assert.Equal(expected, result, precision: 4);
    }

    [Theory]
    [InlineData("kilogram", "pound", 1, 2.20462)]
    [InlineData("gram", "kilogram", 1000, 1)]
    [InlineData("pound", "ounce", 1, 16)]
    public void Convert_Weight_ReturnsExpectedResult(string from, string to, double input, double expected)
    {
        var result = _sut.Convert(ConversionCategory.Weight, from, to, input);

        Assert.Equal(expected, result, precision: 4);
    }

    [Fact]
    public void Convert_UnknownUnit_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            _sut.Convert(ConversionCategory.Length, "meter", "lightyear", 1));
    }

    [Theory]
    [InlineData("Length", true)]
    [InlineData("length", true)]
    [InlineData("TEMPERATURE", true)]
    [InlineData("volume", false)]
    public void TryParseCategory_HandlesKnownAndUnknownCategories(string category, bool expected)
    {
        var result = _sut.TryParseCategory(category, out _);

        Assert.Equal(expected, result);
    }
}
