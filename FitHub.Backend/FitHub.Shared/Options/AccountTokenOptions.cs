namespace FitHub.Shared.Options;

public sealed class AccountTokenOptions
{
    public const string SectionName = "AccountTokens";

    public int PasswordResetMinutes { get; init; } = 60;
    public int InviteDays { get; init; } = 7;
    public int InvitesPerDay { get; init; } = 10;
    public string FrontendBaseUrl { get; init; } = "http://localhost:4200";
}
