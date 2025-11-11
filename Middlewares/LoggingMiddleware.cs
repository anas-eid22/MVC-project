using Serilog;

namespace mvcLab.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var requestPath = context.Request.Path;
            var method = context.Request.Method;

            Log.Information("Incoming Request: {Method} {Path}", method, requestPath);

            try
            {
                await _next(context);
                Log.Information("Response: {StatusCode} for {Path}", context.Response.StatusCode, requestPath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Exception caught in LoggingMiddleware for {Path}", requestPath);

                context.Response.StatusCode = 500;
                context.Response.ContentType = "text/plain";
                await context.Response.WriteAsync("An unexpected error occurred.");

            }
        }
    }
}
