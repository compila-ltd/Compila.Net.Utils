namespace Compila.Net.Utils.Tests;

public class ExtensionsTests
{
	[Theory]
	[InlineData("1.2399", 2, "1.23")]
	[InlineData("-1.2399", 2, "-1.23")]
	[InlineData("1.50", 2, "1.5")]
	[InlineData("7", 3, "7")]
	[InlineData("3.14159265358979", 12, "3.141592653589")]
	[InlineData("1.123456789012345678901234", 20, "1.1234567890123456789")]
	public void TruncateDecimal_TruncatesTowardZero(string value, int places, string expected)
	{
		var result = decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture).TruncateDecimal(places);

		Assert.Equal(expected, result.ToString(System.Globalization.CultureInfo.InvariantCulture));
	}

	[Fact]
	public void TruncateDecimal_DoesNotOverflowOnLargeValues()
	{
		Assert.Equal(decimal.MaxValue, decimal.MaxValue.TruncateDecimal(20));
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(29)]
	public void TruncateDecimal_InvalidPlaces_Throws(int places)
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => 1.5m.TruncateDecimal(places));
	}

	[Theory]
	[InlineData("1.2300", 4)]
	[InlineData("5", 0)]
	[InlineData("-0.001", 3)]
	public void DecimalPlaces_ReturnsScale(string value, int expected)
	{
		Assert.Equal(expected, decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture).DecimalPlaces());
	}

	[Fact]
	public void Base64_RoundTrips()
	{
		const string text = "Compila ñáé €";

		Assert.Equal(text, text.Base64Encode().Base64Decode());
	}

	[Theory]
	[InlineData("short", 10, "short")]
	[InlineData("abcdefghij", 4, "ab...ij")]
	public void TruncateString_KeepsStartAndEnd(string value, int maxLength, string expected)
	{
		Assert.Equal(expected, value.TruncateString(maxLength));
	}
}
