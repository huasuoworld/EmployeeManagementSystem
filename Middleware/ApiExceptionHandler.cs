namespace EmployeeManagentSystem.Middleware
{
    using System.Security.Authentication;
    using Microsoft.AspNetCore.Diagnostics;
    using Microsoft.AspNetCore.Mvc;

    public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var error = exception switch
            {
                AuthenticationException => (
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    "The supplied credentials are invalid."),
                UnauthorizedAccessException => (
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "Access to the requested resource is forbidden."),
                ArgumentException => (
                    StatusCodes.Status400BadRequest,
                    "Bad Request",
                    "One or more request values are invalid."),
                FileNotFoundException or DirectoryNotFoundException => (
                    StatusCodes.Status404NotFound,
                    "Not Found",
                    "The requested resource was not found."),
                InvalidOperationException => (
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    "The requested operation conflicts with the current resource state."),
                _ => ((int StatusCode, string Title, string Detail)?)null
            };

            if (error is null)
            {
                return false;
            }

            logger.LogWarning(
                exception,
                "Handled API exception as HTTP {StatusCode} ({Title}).",
                error.Value.StatusCode,
                error.Value.Title);

            httpContext.Response.StatusCode = error.Value.StatusCode;
            var problemDetails = new ProblemDetails
            {
                Status = error.Value.StatusCode,
                Title = error.Value.Title,
                Detail = error.Value.Detail,
                Instance = httpContext.Request.Path
            };

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: cancellationToken);

            return true;
        }
    }
}
