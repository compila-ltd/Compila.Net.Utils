using System.Security.Cryptography;

namespace Compila.Net.Utils
{
	public static class RandomStringGenerator
	{
		public static string GenerateRandomToken(int length, RandomStringType randomStringType = RandomStringType.AlphaNumeric)
		{
			string chars = randomStringType switch
			{
				RandomStringType.AlphaNumeric => "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789",
				RandomStringType.LowerCaseAlphaNumeric => "abcdefghijklmnopqrstuvwxyz0123456789",
				RandomStringType.UpperCaseAlphaNumeric => "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789",
				RandomStringType.Alpha => "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ",
				RandomStringType.LowerCaseAlpha => "abcdefghijklmnopqrstuvwxyz",
				RandomStringType.UpperCaseAlpha => "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
				RandomStringType.Numeric => "0123456789",
				RandomStringType.Hexadecimal => "0123456789ABCDEF",
				_ => "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789",
			};

			// Cryptographically secure and uniformly distributed (no modulo bias).
			return RandomNumberGenerator.GetString(chars, length);
		}
	}

	public enum RandomStringType
	{
		AlphaNumeric,
		LowerCaseAlphaNumeric,
		UpperCaseAlphaNumeric,
		Alpha,
		LowerCaseAlpha,
		UpperCaseAlpha,
		Numeric,
		Hexadecimal
	}
}
