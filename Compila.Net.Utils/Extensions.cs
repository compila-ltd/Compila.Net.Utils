using System.Text;

namespace Compila.Net.Utils
{
	public static class Extensions
	{
		public static decimal TruncateDecimal(this decimal @this, int places, bool parseDecimals = false)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(places);
			ArgumentOutOfRangeException.ThrowIfGreaterThan(places, 28);

			// Rounding toward zero is a truncation that never overflows; dividing by 1.000…m
			// strips trailing zeros (e.g. 1.50 -> 1.5), as the previous implementation did.
			var truncated = decimal.Round(@this, places, MidpointRounding.ToZero) / 1.0000000000000000000000000000m;

			if (parseDecimals)
				return decimal.Parse(truncated.ToString($"F{places}"));

			return truncated;
		}

		public static int DecimalPlaces(this decimal @this)
		{
			return @this.Scale;
		}

		public static string Base64Encode(this string @this)
		{
			return Convert.ToBase64String(Encoding.UTF8.GetBytes(@this));
		}

		public static string Base64Decode(this string @this)
		{
			return Encoding.UTF8.GetString(Convert.FromBase64String(@this));
		}

		public static string TruncateString(this string @this, int maxLength)
		{
			if (@this.Length <= maxLength)
				return @this;

			var middlePoint = maxLength / 2;
			string start = @this[..middlePoint];
			string end = @this[^middlePoint..];

			return $"{start}...{end}";
		}
	}
}
