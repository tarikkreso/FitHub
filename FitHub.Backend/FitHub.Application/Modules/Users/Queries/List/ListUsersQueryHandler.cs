using FitHub.Application.Modules.Catalog.ProductCategories.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Users.Queries.List
{
    public class ListUsersQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
        : IRequestHandler<ListUsersQuery, PageResult<ListUsersQueryDto>>
    {
        public async Task<PageResult<ListUsersQueryDto>> Handle(
       ListUsersQuery request, CancellationToken ct)
        {
            var q = ctx.Users.AsNoTracking().Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = SearchPattern.Contains(request.Search);
                q = q.Where(x =>
                    EF.Functions.Like(x.Name, search, @"\") ||
                    EF.Functions.Like(x.Surname, search, @"\") ||
                    EF.Functions.Like(x.Email, search, @"\"));
            }

            if (request.RoleId.HasValue)
            {
                q = q.Where(x => x.RoleID == request.RoleId.Value);
            }

            if (request.ExcludeRoleId.HasValue)
            {
                q = q.Where(x => x.RoleID != request.ExcludeRoleId.Value);
            }

            if (request.ActiveOnly)
            {
                q = q.Where(x => x.Status == "Active");
            }

            if (request.ChatEligibleOnly)
            {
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

                    if (currentRoleId == 1)
                    {
                        q = q.Where(x => x.RoleID == 2 && ctx.Orders.Any(order =>
                            !order.IsDeleted &&
                            order.UserID == currentUserId &&
                            (order.Status == "Paid" || order.Status == "Completed") &&
                            order.Items.Any(item => item.FitnessPlan.UserID == x.UserID)));
                    }
                    else if (currentRoleId == 2)
                    {
                        q = q.Where(x => x.RoleID == 1 && ctx.Orders.Any(order =>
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
            }

            var projectedQuery = q.OrderBy(x => x.Name)
                .Select(x => new ListUsersQueryDto
                {
                    Id = x.UserID,
                    Name = x.Name,
                    Surname = x.Surname,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    Gender = x.Gender ? "Male" : "Female",
                    Status = x.Status,
                    Address = x.Address,
                    RoleID = x.RoleID,
                    CenterID = x.CenterID
                });

            return await PageResult<ListUsersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}
