using System.Text.Json;
using System.Text.Json.Serialization;

namespace Compila.Net.Utils.Errors
{
	public abstract class ErrorDetailsBase
	{
		[JsonPropertyName("statusCode")]
		public int StatusCode { get; set; }
		[JsonPropertyName("message")]
		public string Message { get; set; }

		public ErrorDetailsBase(string message, int statusCode)
		{
			Message = message;
			StatusCode = statusCode;
		}

		// Serialize using the runtime type so derived properties (errorCode, errors) are included.
		public override string ToString() => JsonSerializer.Serialize(this, GetType());
	}

	public class ErrorDetails : ErrorDetailsBase
	{
		public ErrorDetails(string message, int statusCode) : base(message, statusCode) { }
	}

	public class ErrorDetailsList : ErrorDetailsBase
	{
		[JsonPropertyName("errors")]
		public List<string> Errors { get; set; } = [];

		public ErrorDetailsList(string message, int statusCode) : base(message, statusCode) { }
	}

	public class ErrorDetailsWithCode : ErrorDetailsBase
	{
		[JsonPropertyName("errorCode")]
		public string? ErrorCode { get; set; }

		public ErrorDetailsWithCode(string message, int statusCode, string errorCode) : base(message, statusCode)
		{
			ErrorCode = errorCode;
		}
	}
}
