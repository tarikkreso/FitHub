using FitHub.Application.Abstractions;
using FitHub.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.List;

public sealed class ListFitnessPlansQueryHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<ListFitnessPlansQuery, PageResult<ListFitnessPlansQueryDto>>
{
    public async Task<PageResult<ListFitnessPlansQueryDto>> Handle(ListFitnessPlansQuery request, CancellationToken ct)
    {
        var query = ctx.FitnessPlans.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            query = query.Where(x =>
                EF.Functions.Like(x.Title, pattern, @"\") ||
                (x.Description != null && EF.Functions.Like(x.Description, pattern, @"\")));
        }

        if (user != null)
        {
            var centerId = user.CenterId;
            if (centerId.HasValue)
            {
                query = query.Where(x => x.CenterID == centerId.Value);
            }
        }

        if (request.CenterID.HasValue)
        {
            query = query.Where(x => x.CenterID == request.CenterID.Value);
        }

        if (request.FitnessPlanTypeID.HasValue)
        {
            query = query.Where(x => x.FitnessPlanTypeID == request.FitnessPlanTypeID.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Difficulty))
        {
            var difficulty = request.Difficulty.Trim().ToLowerInvariant();
            query = query.Where(x => x.Difficulty.ToLower() == difficulty);
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(x => x.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(x => x.Price <= request.MaxPrice.Value);
        }

        if (request.CreatedFrom.HasValue)
        {
            query = query.Where(x => x.CreatedAtUtc >= request.CreatedFrom.Value);
        }

        if (request.CreatedTo.HasValue)
        {
            query = query.Where(x => x.CreatedAtUtc <= request.CreatedTo.Value);
        }

        query = request.OrderBy switch
        {
            "price_asc" => query.OrderBy(fp => fp.Price).ThenBy(fp => fp.PlanID),
            "price_desc" => query.OrderByDescending(fp => fp.Price).ThenBy(fp => fp.PlanID),
            "date_asc" => query.OrderBy(fp => fp.CreatedAtUtc).ThenBy(fp => fp.PlanID),
            "date_desc" => query.OrderByDescending(fp => fp.CreatedAtUtc).ThenBy(fp => fp.PlanID),
            "rating_desc" => query.OrderByDescending(fp => fp.Reviews.Where(r => !r.IsDeleted).Average(r => (float?)r.Rating)).ThenBy(fp => fp.PlanID),
            null or "" => query.OrderBy(fp => fp.PlanID),
            _ => query.OrderBy(fp => fp.Title).ThenBy(fp => fp.PlanID)
        };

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
                ReviewsNumber = x.Reviews.Count(r => !r.IsDeleted),
                AverageRating = x.Reviews.Where(r => !r.IsDeleted).Average(r => (float?)r.Rating),
                CenterID = x.CenterID,
                FitnessPlanTypeID = x.FitnessPlanTypeID,
                FitnessPlanTypeTitle = x.FitnessPlanType != null ? x.FitnessPlanType.Title : null,
                CenterName = x.Center != null ? x.Center.Name : null,
                UserID = x.UserID,
                CreatedAtUtc = x.CreatedAtUtc
            });

        return await PageResult<ListFitnessPlansQueryDto>.FromQueryableAsync(dtoQuery, request.Paging, ct);
    }
}
