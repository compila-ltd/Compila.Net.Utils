namespace Compila.Net.Utils.Errors.ErrorCodes.Authentication
{
    public static class ErrorCodesExtensions
    {
        /// <summary>
        /// Fills <see cref="ErrorCodesBase.AuthenticationErrors"/> with the default authentication error keys.
        /// </summary>
        public static ErrorCodesBase GenerateBasicAuthenticationErrors(this ErrorCodesBase @this)
        {
            @this.AuthenticationErrors = new ErrorDictionary
            {
                { AuthenticationErrorCodes.InvalidCredentials, "invalid_credentials" },
                { AuthenticationErrorCodes.NotConfirmedEmail, "email_not_confirmed" },
                { AuthenticationErrorCodes.DuplicatedEmail, "duplicated_email" },
                { AuthenticationErrorCodes.PasswordTooShort, "password_too_short" },
                { AuthenticationErrorCodes.PasswordTooWeak, "weak_password" },
                { AuthenticationErrorCodes.ErrorConfirmingEmail, "error_confirming_email" },
                { AuthenticationErrorCodes.InvalidEmailConfirmationToken, "invalid_email_confirmation_token" },
                { AuthenticationErrorCodes.EmailConfirmationThresholdReached, "email_confirmation_threshold_reached" }
            };

            return @this;
        }
    }
}
