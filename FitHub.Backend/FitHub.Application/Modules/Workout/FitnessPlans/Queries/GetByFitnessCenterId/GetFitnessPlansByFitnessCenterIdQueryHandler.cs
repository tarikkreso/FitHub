using FitHub.Application.Modules.Workout.FitnessPlans.Queries.GetByFitnessCenterId;
using FitHub.Application.Modules.Workout.FitnessPlans.Queries.GetById;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.GetByFitnessCenterId
{
    public sealed class GetFitnessPlansByFitnessCenterIdQueryHandler(IAppDbContext ctx) : IRequestHandler<GetFitnessPlansByFitnessCenterIdQuery, GetFitnessPlansByFitnessCenterIdQueryDto>
    {
        public async Task<GetFitnessPlansByFitnessCenterIdQueryDto> Handle(GetFitnessPlansByFitnessCenterIdQuery request, CancellationToken ct)
        {
            var dto = await ctx.FitnessPlans
                .Where(x => x.CenterID == request.FitnessCenterId)
                .Select(x => new GetFitnessPlansByFitnessCenterIdQueryDto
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
                    FitnessPlanTypeID = x.FitnessPlanTypeID
                })
                .FirstOrDefaultAsync(ct);

            if (dto is null) throw new MarketNotFoundException($"Fitness center (ID={request.FitnessCenterId}) doesn't exist.");

            return dto;
        }
    }

}

