using Compila.Net.Utils.Errors;
using Compila.Net.Utils.Errors.ErrorCodes;
using Compila.Net.Utils.Errors.ErrorCodes.Authentication;
using Compila.Net.Utils.Exceptions;

namespace Compila.Net.Utils.Tests;

public class ErrorsTests
{
	private sealed class AppErrorCodes : ErrorCodesBase { }

	[Fact]
	public void ErrorDetailsWithCode_ToString_IncludesErrorCode()
	{
		var json = new ErrorDetailsWithCode("Bad credentials", 400, AuthenticationErrorCodes.InvalidCredentials).ToString();

		Assert.Equal("{\"errorCode\":\"E400001\",\"statusCode\":400,\"message\":\"Bad credentials\"}", json);
	}

	[Fact]
	public void ErrorDetailsList_ToString_IncludesErrors()
	{
		var details = new ErrorDetailsList("Validation failed", 422) { Errors = ["a", "b"] };

		Assert.Contains("\"errors\":[\"a\",\"b\"]", details.ToString());
	}

	[Fact]
	public void GenerateBasicAuthenticationErrors_FillsDictionary()
	{
		var codes = new AppErrorCodes().GenerateBasicAuthenticationErrors();

		Assert.Equal("invalid_credentials", codes.AuthenticationErrors.GetError(AuthenticationErrorCodes.InvalidCredentials));
		Assert.Equal("email_confirmation_threshold_reached", codes.AuthenticationErrors.GetError(AuthenticationErrorCodes.EmailConfirmationThresholdReached));
	}

	[Fact]
	public void ErrorDictionary_UnknownCode_ReturnsUnknownError()
	{
		var dictionary = new ErrorDictionary { { "E1", "known" } };

		Assert.Equal("known", dictionary.GetError("E1"));
		Assert.Equal("unknown_error", dictionary.GetError("E2"));
		Assert.Equal("unknown_error", dictionary.GetError(new ErrorDetailsWithCode("m", 400, "E2")));
	}

	[Fact]
	public void InternalNullArgumentException_ExposesIsInternalAndMessage()
	{
		var ex = new InternalNullArgumentException("Something was null", isInternal: false);

		Assert.False(ex.IsInternal);
		Assert.Equal("Something was null", ex.Message);
	}

	[Fact]
	public void NullParameterException_SetsParamName()
	{
		var ex = new NullParameterException("userId");

		Assert.Equal("userId", ex.ParamName);
	}
}
