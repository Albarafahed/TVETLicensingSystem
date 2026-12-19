using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TVETLicensing.Application.Exceptions;

namespace TVETLicensing.Api.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            logger.LogDebug("Request cancelled by client. TraceId: {TraceId}", context.TraceIdentifier);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted) throw;

            var (statusCode, title) = exception switch
            {
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
                ForbiddenAccessException => (StatusCodes.Status403Forbidden, "Access denied"),
                UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Authentication required"),
                ValidationException => (StatusCodes.Status400BadRequest, "Validation failed"),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request"),
                ConflictException => (StatusCodes.Status409Conflict, "Operation conflict"),
                DbUpdateException => (StatusCodes.Status409Conflict, "Data conflict"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
            };

            if (statusCode >= 500)
                logger.LogError(exception, "Unhandled server error. TraceId: {TraceId}", context.TraceIdentifier);
            else
                logger.LogWarning("Request failed ({StatusCode}): {Type}. TraceId: {TraceId}", statusCode, exception.GetType().Name, context.TraceIdentifier);

            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            var detail = statusCode switch
            {
                >= 500 => "Please try again later.",
                StatusCodes.Status409Conflict when exception is DbUpdateException =>
                    "The change conflicts with existing data or is referenced by other records.",
                _ => exception.Message
            };

            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path,
                Extensions = { ["traceId"] = context.TraceIdentifier }
            }, context.RequestAborted);
        }
    }
}
