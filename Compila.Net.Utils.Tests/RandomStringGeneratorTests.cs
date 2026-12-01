namespace Compila.Net.Utils.Tests;

public class RandomStringGeneratorTests
{
	[Theory]
	[InlineData(RandomStringType.AlphaNumeric, "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789")]
	[InlineData(RandomStringType.LowerCaseAlphaNumeric, "abcdefghijklmnopqrstuvwxyz0123456789")]
	[InlineData(RandomStringType.UpperCaseAlphaNumeric, "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789")]
	[InlineData(RandomStringType.Alpha, "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ")]
	[InlineData(RandomStringType.LowerCaseAlpha, "abcdefghijklmnopqrstuvwxyz")]
	[InlineData(RandomStringType.UpperCaseAlpha, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")]
	[InlineData(RandomStringType.Numeric, "0123456789")]
	[InlineData(RandomStringType.Hexadecimal, "0123456789ABCDEF")]
	public void GenerateRandomToken_UsesOnlyAllowedCharacters(RandomStringType type, string allowed)
	{
		var token = RandomStringGenerator.GenerateRandomToken(256, type);

		Assert.Equal(256, token.Length);
		Assert.All(token, c => Assert.Contains(c, allowed));
	}

	[Fact]
	public void GenerateRandomToken_ZeroLength_ReturnsEmpty()
	{
		Assert.Equal(string.Empty, RandomStringGenerator.GenerateRandomToken(0));
	}

	[Fact]
	public void GenerateRandomToken_ProducesDifferentValues()
	{
		Assert.NotEqual(RandomStringGenerator.GenerateRandomToken(32), RandomStringGenerator.GenerateRandomToken(32));
	}
}
