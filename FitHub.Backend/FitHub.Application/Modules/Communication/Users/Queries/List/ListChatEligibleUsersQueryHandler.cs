namespace FitHub.Application.Modules.Communication.Users.Queries.List;

/// <summary>
/// Lists the users the current user is allowed to start a conversation with:
/// a client (role 1) may message trainers (role 2) whose plans they purchased,
/// and a trainer may message clients who purchased their plans. Admins (role 3)
/// are never chat partners.
/// </summary>
public sealed class ListChatEligibleUsersQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListChatEligibleUsersQuery, PageResult<ChatEligibleUserDto>>
{
    private const int ClientRoleId = 1;
    private const int TrainerRoleId = 2;
    private const int AdminRoleId = 3;

    public async Task<PageResult<ChatEligibleUserDto>> Handle(
        ListChatEligibleUsersQuery request, CancellationToken ct)
    {
        var q = ctx.Users
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == "Active" && x.RoleID != AdminRoleId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = SearchPattern.Contains(request.Search);
            q = q.Where(x =>
                EF.Functions.Like(x.Name, search, @"\") ||
                EF.Functions.Like(x.Surname, search, @"\"));
        }

        if (currentUser.UserId is null)
        {
            q = q.Where(_ => false);
        }
        else
        {
            var currentUserId = currentUser.UserId.Value;
            var currentRoleId = await ctx.Users
                .AsNoTracking()
                .Where(x => x.UserID == currentUserId && !x.IsDeleted && x.Status == "Active")
                .Select(x => (int?)x.RoleID)
                .FirstOrDefaultAsync(ct);

            if (currentRoleId == ClientRoleId)
            {
                q = q.Where(x => x.RoleID == TrainerRoleId && ctx.Orders.Any(order =>
                    !order.IsDeleted &&
                    order.UserID == currentUserId &&
                    (order.Status == "Paid" || order.Status == "Completed") &&
                    order.Items.Any(item => item.FitnessPlan.UserID == x.UserID)));
            }
            else if (currentRoleId == TrainerRoleId)
            {
                q = q.Where(x => x.RoleID == ClientRoleId && ctx.Orders.Any(order =>
                    !order.IsDeleted &&
                    order.UserID == x.UserID &&
                    (order.Status == "Paid" || order.Status == "Completed") &&
                    order.Items.Any(item => item.FitnessPlan.UserID == currentUserId)));
            }
            else
            {
                q = q.Where(_ => false);
            }
        }

        var projectedQuery = q.OrderBy(x => x.Name)
            .Select(x => new ChatEligibleUserDto
            {
                Id = x.UserID,
                Name = x.Name,
                Surname = x.Surname,
                RoleID = x.RoleID
            });

        return await PageResult<ChatEligibleUserDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
