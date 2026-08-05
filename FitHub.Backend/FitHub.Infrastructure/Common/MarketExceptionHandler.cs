using FluentValidation;
using FitHub.Application.Common.Exceptions;
using FitHub.Shared.Dtos;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace FitHub.Infrastructure.Common;

/// <summary>
/// Global exception handler for unhandled exceptions.
/// Keeps the same ErrorDto format as the previous middleware.
/// </summary>
public sealed class MarketExceptionHandler(
    ILogger<MarketExceptionHandler> logger,
    IHostEnvironment env
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        // If the response has already started, let it bubble up
        if (ctx.Response.HasStarted)
        {
            logger.LogWarning(ex, "Response already started, letting the exception bubble.");
            return false;
        }

        var traceId = Activity.Current?.Id ?? ctx.TraceIdentifier;

        logger.LogError(ex,
            "Unhandled exception. Path: {Path}, Method: {Method}, TraceId: {TraceId}, User: {User}",
            ctx.Request.Path,
            ctx.Request.Method,
            traceId,
            ctx.User.Identity?.Name ?? "anonymous");


        ctx.Response.ContentType = "application/json";
        ctx.Response.StatusCode = ex switch
        {
            MarketNotFoundException => StatusCodes.Status404NotFound,
            MarketUnauthorizedException => ctx.User.Identity?.IsAuthenticated == true
                ? StatusCodes.Status403Forbidden
                : StatusCodes.Status401Unauthorized,
            MarketConflictException => StatusCodes.Status409Conflict,
            MarketBusinessRuleException bre => bre.StatusCode,
            ValidationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        var error = BuildErrorDto(ex, env.IsDevelopment(), traceId);

        await ctx.Response.WriteAsJsonAsync(error, cancellationToken: ct);
        return true; // prevents rethrowing the exception
    }

    private static ErrorDto BuildErrorDto(Exception ex, bool isDev, string traceId)
    {
        string code = "internal.error";
        string message = "An error occurred. Please try again.";

        switch (ex)
        {
            // Business rules carry their own domain code (e.g. "media.file_too_large"),
            // so the client can localize and handle them individually.
            case MarketBusinessRuleException bre:
                code = bre.Code;
                message = ex.Message;
                break;

            case MarketNotFoundException:
                code = "entity.not_found";
                message = ex.Message;
                break;

            case MarketUnauthorizedException:
                code = "entity.unauthorized";
                message = ex.Message;
                break;

            case MarketConflictException:
                code = "entity.conflict";
                message = ex.Message;
                break;

            case ValidationException vex:
                code = "validation.error";
                var validationErrors = vex.Errors?.Select(e => $"{e.PropertyName}: {e.ErrorMessage}").ToList() ?? [];
                message = validationErrors.Count > 0
                    ? "Validation failed: " + string.Join("; ", validationErrors)
                    : ex.Message;
                break;
        }

        return new ErrorDto
        {
            Code = code,
            Message = message,
            TraceId = traceId,
            Details = isDev ? ex.ToString() : null // stack trace only in Development environment
        };
    }
}
