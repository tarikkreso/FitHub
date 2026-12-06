namespace FitHub.Application.Modules.Auth.AccountTokens.Queries.MyInvites;

public sealed class ListMyInvitesQuery : IRequest<List<MyInviteDto>>
{
}

public sealed class MyInviteDto
{
    public string Email { get; init; } = string.Empty;
    public DateTime SentAtUtc { get; init; }
    public string Status { get; init; } = string.Empty;
}
