using System.Globalization;

namespace HttpService.Exceptions
{
    public class HttpServiceException : Exception
    {
        public HttpServiceException() : base() { }

        public HttpServiceException(string message) : base(message) { }

        public HttpServiceException(string message, params object[] args) : base(string.Format(CultureInfo.CurrentCulture, message, args)) { }
    }
}
