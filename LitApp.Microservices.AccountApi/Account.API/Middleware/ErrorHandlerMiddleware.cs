using HttpService.Exceptions;
using System.Net;
using System.Text.Json;

namespace Account.API.Middleware
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;
        public ErrorHandlerMiddleware(
            RequestDelegate next,
            ILogger logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
                _logger.LogInformation(context.Request.RouteValues.ToString());
            }
            catch (Exception error)
            {
                var response = context.Response;
                switch (error)
                {
                    case HttpServiceException:
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;

                    case ApplicationException:
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;

                    default:
                        _logger.LogError(error, error.Message);
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }
                var result = JsonSerializer.Serialize(new { message = error?.Message });
                await response.WriteAsJsonAsync(result);
            }
        }
    }
}
