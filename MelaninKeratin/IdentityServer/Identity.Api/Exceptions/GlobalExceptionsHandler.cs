
   using Microsoft.AspNetCore.Diagnostics;
   using Microsoft.AspNetCore.Mvc;
   using Microsoft.EntityFrameworkCore;

    namespace Identity.Api.Exceptions;

    public sealed class GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (httpContext.Response.HasStarted)
                return false;

            var (statusCode, title, detail) = exception switch
            {
                KeyNotFoundException ex =>
                    (StatusCodes.Status404NotFound,
                        "Resource not found",
                        ex.Message),

                ArgumentException ex =>
                    (StatusCodes.Status400BadRequest,
                        "Invalid request",
                        ex.Message),

                UnauthorizedAccessException ex =>
                    (StatusCodes.Status403Forbidden,
                        "Forbidden",
                        ex.Message),

                InvalidOperationException ex =>
                    (StatusCodes.Status409Conflict,
                        "Operation conflict",
                        ex.Message),

                DbUpdateConcurrencyException =>
                    (StatusCodes.Status409Conflict,
                        "Concurrency conflict",
                        "The resource was modified by another operation. Please refresh and try again."),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                        "Internal server error",
                        "An unexpected error occurred. Please try again later.")
            };

            if (statusCode >= 500)
            {
                logger.LogError(
                    exception,
                    "An unexpected error occurred while processing {Path}",
                    httpContext.Request.Path);
            }
            else
            {
                logger.LogWarning(
                    exception,
                    "Request failed with status {StatusCode}: {Message}",
                    statusCode,
                    exception.Message);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }
    }

