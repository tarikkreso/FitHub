namespace FitHub.Shared.Dtos;

/// <summary>
/// Standard API error response.
/// </summary>
public sealed class ErrorDto
{
    /// <summary>
    /// Application-level error code. Either a generic one ("validation.error",
    /// "entity.not_found", "entity.conflict") or the specific domain code carried
    /// by a business rule violation (e.g. "media.file_too_large").
    /// </summary>
    public string Code { get; set; } = default!;

    /// <summary>
    /// Human-readable message for the client.
    /// </summary>
    public string Message { get; set; } = default!;

    /// <summary>
    /// Unique trace identifier for debugging.
    /// </summary>
    public string? TraceId { get; set; }

    /// <summary>
    /// Detailed stack trace, included only in Development environment. (optional)
    /// </summary>
    public string? Details { get; set; }
}
