using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // Needed for AnyAsync

namespace FitHub.Application.Modules.Reviews.Commands.Create
{
    public sealed class CreateReviewCommandHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<CreateReviewCommand, int>
    {
        public async Task<int> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
        {
            var userId = user.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");
            
            var centerId = user.CenterId ?? throw new MarketBusinessRuleException("review.center_missing", "Cannot determine the user's fitness center.", statusCode: 409);

            bool hasPurchased = await ctx.Orders
                                        .Where(o => o.UserID == userId && !o.IsDeleted)
                                        .SelectMany(o => o.Items) 
                                        .AnyAsync(i => i.FitnessPlanID == request.FitnessPlanID, cancellationToken);

            if (!hasPurchased)
            {
                throw new MarketBusinessRuleException("review.purchase_required", "You have to buy the plan in order to review it.", statusCode: 409);
            }

            var review = new Domain.Entities.Training.Reviews
            {
                Rating = request.Rating,
                Comment = request.Comment,
                FitnessPlanID = request.FitnessPlanID,
                
                CenterID = centerId,
                
                UserID = userId,
                CreatedAtUTC = DateTime.UtcNow,
                IsDeleted = false
            };

           
            
            ctx.Reviews.Add(review);
            await ctx.SaveChangesAsync(cancellationToken);

            return review.ReviewID;
        }
    }
}
