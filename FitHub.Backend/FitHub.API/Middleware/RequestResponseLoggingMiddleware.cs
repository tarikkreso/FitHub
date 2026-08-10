using System.Diagnostics;

using System.Text;

namespace FitHub.API.Middleware;

/// <summary>
/// Middleware that logs incoming HTTP requests and outgoing responses,
/// including duration, method, path, and status code.
/// </summary>
public sealed class RequestResponseLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestResponseLoggingMiddleware> logger)
{
    private const int SlowRequestThresholdMs = 400; // 400 ms

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var request = context.Request;

        // Buffer responses so the test host receives a stream implementation that supports
        // System.Text.Json's PipeWriter fast path. Bodies are intentionally never read or
        // logged, because they may contain passwords, access tokens, or personal data.
        var originalBodyStream = context.Response.Body;
        await using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await next(context);
        }
        catch
        {
            context.Response.Body = originalBodyStream;
            throw;
        }

        stopwatch.Stop();

        var logMessage = new StringBuilder()
            .AppendLine("HTTP Request/Response Log:")
            .AppendLine($"  Path: {request.Path}")
            .AppendLine($"  Method: {request.Method}")
            .AppendLine($"  Status: {context.Response.StatusCode}")
            .AppendLine($"  Duration: {stopwatch.ElapsedMilliseconds} ms");

        var elapsed = stopwatch.ElapsedMilliseconds;
        if (elapsed > SlowRequestThresholdMs)
        {
            logger.LogWarning("[SLOW REQUEST] {Path} took {Elapsed} ms", request.Path, elapsed);

            // safe disk write (does not break response if folder is missing)
            try
            {
                var logDir = Path.Combine(AppContext.BaseDirectory, "Logs");
                Directory.CreateDirectory(logDir);
                var logPath = Path.Combine(logDir, "slow-requests.log");
                await File.AppendAllTextAsync(logPath, $"{DateTime.UtcNow:u} | {request.Path} | {elapsed} ms{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed writing slow-request log.");
            }
        }

        logger.LogInformation("{Log}", logMessage.ToString());

        context.Response.Body = originalBodyStream;
        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBodyStream);
    }
}
