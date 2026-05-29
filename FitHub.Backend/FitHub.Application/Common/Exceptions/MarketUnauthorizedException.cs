namespace FitHub.Application.Common.Exceptions;

public sealed class MarketUnauthorizedException : Exception
{
    public MarketUnauthorizedException()
        : base("Authentication is required.") { }

    public MarketUnauthorizedException(string message)
        : base(message) { }
}
