using FitHub.Application.Modules.Users.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.FitnessCenters.Queries.List
{
    public class ListFitnessCentersQueryHandler(IAppDbContext ctx)
        : IRequestHandler<ListFitnessCentersQuery, PageResult<ListFitnessCentersQueryDto>>
    {
        public async Task<PageResult<ListFitnessCentersQueryDto>> Handle(
       ListFitnessCentersQuery request, CancellationToken ct)
        {
            var q = ctx.FitnessCenters.AsNoTracking().Where(x => !x.IsDeleted);
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var pattern = SearchPattern.Contains(request.Search);
                q = q.Where(x =>
                    EF.Functions.Like(x.Name, pattern, @"\") ||
                    (x.Location != null && EF.Functions.Like(x.Location, pattern, @"\")));
            }

            var projectedQuery = q.OrderBy(x => x.Name)
                .Select(x => new ListFitnessCentersQueryDto
                {
                    Id = x.CenterID,
                    Name = x.Name,
                    Location = x.Location,
                    Capacity = x.Capacity
                });

            return await PageResult<ListFitnessCentersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}
