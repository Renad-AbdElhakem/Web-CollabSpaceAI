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
               // logger.LogError(ex, "An unexpected error occurred while processing the request.");
               
                logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                context.Request.Method, context.Request.Path);
                
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    status = 500,
                    message = "An unexpected error occurred. Please try again later."
                });
            }
        }
    }
}