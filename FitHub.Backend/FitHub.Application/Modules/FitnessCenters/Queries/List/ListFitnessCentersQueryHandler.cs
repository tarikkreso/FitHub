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

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var pattern = SearchPattern.Contains(request.Name);
                q = q.Where(x => EF.Functions.Like(x.Name, pattern, @"\"));
            }

            if (!string.IsNullOrWhiteSpace(request.Location))
            {
                var pattern = SearchPattern.Contains(request.Location);
                q = q.Where(x => x.Location != null && EF.Functions.Like(x.Location, pattern, @"\"));
            }

            if (request.MinCapacity.HasValue)
                q = q.Where(x => x.Capacity >= request.MinCapacity.Value);

            if (request.MaxCapacity.HasValue)
                q = q.Where(x => x.Capacity <= request.MaxCapacity.Value);

            if (request.IsActive.HasValue)
                q = q.Where(x => x.IsActive == request.IsActive.Value);

            var projectedQuery = q.OrderBy(x => x.Name)
                .Select(x => new ListFitnessCentersQueryDto
                {
                    Id = x.CenterID,
                    Name = x.Name,
                    Location = x.Location,
                    Capacity = x.Capacity,
                    IsActive = x.IsActive
                });

            return await PageResult<ListFitnessCentersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
}
