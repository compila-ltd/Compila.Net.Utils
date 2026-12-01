namespace Compila.Net.Utils.Exceptions
{
	public class NullParameterException : ArgumentNullException
    {
        public NullParameterException(string paramName) : base(paramName: paramName, $"{paramName} can't be null.") { }
    }

    public class InternalNullArgumentException : ArgumentNullException
    {
        public bool IsInternal { get; }

        public InternalNullArgumentException(string message, bool isInternal = true) : base(message: message, null)
        {
            IsInternal = isInternal;
        }
    }
}
