using FitHub.Application.Modules.Catalog.ProductCategories.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Users.Queries.List
{
    public class ListUsersQueryHandler(IAppDbContext ctx)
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
