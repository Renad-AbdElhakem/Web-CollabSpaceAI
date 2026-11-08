namespace CollabSpaceAI.API.Middlewares
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate requestDelegate;
        private readonly ILogger<GlobalExceptionMiddleware> logger;

        public GlobalExceptionMiddleware(RequestDelegate _requestDelegate, ILogger<GlobalExceptionMiddleware> _logger)
        {
            requestDelegate = _requestDelegate;
            logger = _logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await requestDelegate(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception on {Method} {Path}", context.Request.Method, context.Request.Path);

                var statusCode = ex switch
                {
                    KeyNotFoundException => StatusCodes.Status404NotFound,
                    ArgumentException => StatusCodes.Status400BadRequest,
                    UnauthorizedAccessException => StatusCodes.Status403Forbidden,
                    _ => StatusCodes.Status500InternalServerError
                };

                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    status = statusCode,
                    message = statusCode == 500 ? "An unexpected error occurred. Please try again later." : ex.Message
                });
            }
        }
    }
}