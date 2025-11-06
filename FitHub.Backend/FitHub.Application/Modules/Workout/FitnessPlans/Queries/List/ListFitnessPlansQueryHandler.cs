using FitHub.Application.Abstractions;
using FitHub.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.List;

public sealed class ListFitnessPlansQueryHandler(IAppDbContext ctx) : IRequestHandler<ListFitnessPlansQuery, PageResult<ListFitnessPlansQueryDto>>
{
    public async Task<PageResult<ListFitnessPlansQueryDto>> Handle(ListFitnessPlansQuery request, CancellationToken ct)
    {
        var query = ctx.FitnessPlans.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.Trim().ToLowerInvariant();
            query = query.Where(x => x.Title.ToLower().Contains(s) || (x.Description != null && x.Description.ToLower().Contains(s)));
        }

        if (request.CenterID.HasValue)
        {
            query = query.Where(x => x.CenterID == request.CenterID.Value);
        }

        var dtoQuery = query
            .Select(x => new ListFitnessPlansQueryDto
            {
                PlanID = x.PlanID,
                Title = x.Title,
                Description = x.Description,
                Difficulty = x.Difficulty,
                Price = x.Price,
                DailyDurationInMinutes = x.DailyDurationInMinutes,
                DurationInWeeks = x.DurationInWeeks,
                ReviewsNumber = x.ReviewsNumber,
                AverageRating = x.AverageRating,
                CenterID = x.CenterID,
                FitnessPlanTypeID = x.FitnessPlanTypeID,
                UserID = x.UserID
            })
            .OrderBy(x => x.PlanID);

        return await PageResult<ListFitnessPlansQueryDto>.FromQueryableAsync(dtoQuery, request.Paging, ct);
    }
}
