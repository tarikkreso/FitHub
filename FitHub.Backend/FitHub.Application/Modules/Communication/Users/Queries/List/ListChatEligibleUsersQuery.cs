namespace FitHub.Application.Modules.Communication.Users.Queries.List;

public sealed class ListChatEligibleUsersQuery : BasePagedQuery<ChatEligibleUserDto>
{
    public string? Search { get; init; }
}
