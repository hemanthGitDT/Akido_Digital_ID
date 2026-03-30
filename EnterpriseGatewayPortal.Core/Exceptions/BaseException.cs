namespace EnterpriseGatewayPortal.Core.Exceptions
{
    public abstract class BaseException : Exception
    {
        protected int StatusCode { get; }
        public int ErrorCode { get; set; } = 0;
        public string ErrorMessage { get; set; } = string.Empty;

        protected BaseException() : base()
        {
        }

        protected BaseException(string message) : base(message)
        {
        }

        protected BaseException(string message, Exception ex) : base(message, ex)
        {
        }

        protected BaseException(string message, int statusCode) : this(message)
        {
            StatusCode = statusCode;
        }

        protected BaseException(int errorCode, string errorMessage) : this(errorMessage)
        {
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }
    }
}
