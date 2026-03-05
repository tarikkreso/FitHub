using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Reviews.Commands.Create
{
    public sealed class CreateReviewCommandHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<CreateReviewCommand, int>
    {
        public async Task<int> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
        {
            var userId = user.UserId ?? throw new UnauthorizedAccessException("Korisnik nije prijavljen.");
            var centerId = user.CenterId;

            bool hasPurchased = await ctx.Orders
                .AnyAsync(o => o.UserID == userId
                            && !o.IsDeleted
                            && o.Items.Any(i => i.FitnessPlanID == request.FitnessPlanID),
                          cancellationToken);

            if (!hasPurchased)
            {
                throw new InvalidOperationException("Ne možete ostaviti recenziju za program koji niste prethodno kupili.");
            }

            bool alreadyReviewed = await ctx.Reviews
                .AnyAsync(r => r.UserID == userId
                            && r.FitnessPlanID == request.FitnessPlanID
                            && !r.IsDeleted,
                          cancellationToken);

            if (alreadyReviewed)
            {
                throw new InvalidOperationException("Već ste ostavili recenziju za ovaj program.");
            }

            var review = new Domain.Entities.Training.Reviews
            {
                Rating = request.Rating,
                Comment = request.Comment,
                FitnessPlanID = request.FitnessPlanID,
                CenterID = centerId??1,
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
