using FitHub.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FitHub.Application.Common.Exceptions;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.GetById;

public sealed class GetFitnessPlanByIdQueryHandler(IAppDbContext ctx) : IRequestHandler<GetFitnessPlanByIdQuery, GetFitnessPlanByIdQueryDto>
{
    public async Task<GetFitnessPlanByIdQueryDto> Handle(GetFitnessPlanByIdQuery request, CancellationToken ct)
    {
        var dto = await ctx.FitnessPlans
            .AsNoTracking()
            .Where(x => x.PlanID == request.Id && !x.IsDeleted)
            .Select(x => new GetFitnessPlanByIdQueryDto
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
                FitnessPlanTypeTitle = x.FitnessPlanType != null ? x.FitnessPlanType.Title : null,
                CenterName = x.Center != null ? x.Center.Name : null,
                UserID = x.UserID,
                CreatedAtUtc = x.CreatedAtUtc,
                ModifiedAtUtc = x.ModifiedAtUtc,
                Variants = x.Variants
                    .Where(v => !v.IsDeleted)
                    .OrderBy(v => v.DurationInWeeks)
                    .Select(v => new FitnessPlanVariantDto
                    {
                        VariantID = v.VariantID,
                        Name = v.Name,
                        DurationInWeeks = v.DurationInWeeks,
                        Price = v.Price
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (dto is null) throw new MarketNotFoundException($"Fitness plan (ID={request.Id}) doesn't exist.");

        return dto;
    }
}
