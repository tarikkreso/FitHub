namespace FitHub.Application.Common.Exceptions;

/// <summary>
/// Represents an error that occurs when a business rule is violated.
///
/// Such errors do not indicate system issues (e.g., null reference),
/// but situations where a request cannot be executed because it would
/// violate business logic.
///
/// Example: attempting to disable a category that still contains active products.
/// </summary>
public sealed class MarketBusinessRuleException : Exception
{
    /// <summary>
    /// Default status for a violated business rule. Kept at 409 to match this
    /// exception's historical behavior for any call site that does not explicitly
    /// choose a status — changing this default would silently change the response
    /// code for every existing caller. New call sites should pass an explicit
    /// <paramref name="statusCode"/> that matches the failure (e.g. 400 for invalid
    /// input, 409 for a genuine state conflict) rather than relying on this default.
    /// </summary>
    public const int DefaultStatusCode = 409; // Conflict

    public string Code { get; }

    /// <summary>
    /// HTTP status this rule should surface as. Individual rules should pass an
    /// explicit value that matches the failure (e.g. 400 for bad client input,
    /// 409 for a genuine state conflict); this only exists as a safety net.
    /// </summary>
    public int StatusCode { get; }

    public MarketBusinessRuleException(string code, string message, int statusCode = DefaultStatusCode)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public MarketBusinessRuleException(string code, string message, Exception? innerException, int statusCode = DefaultStatusCode)
        : base(message, innerException)
    {
        Code = code;
        StatusCode = statusCode;
    }
}