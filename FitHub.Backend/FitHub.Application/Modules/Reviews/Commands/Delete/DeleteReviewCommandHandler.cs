using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Reviews.Commands.Delete
{
    public class DeleteReviewCommandHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<DeleteReviewCommand>
    {
        public async Task Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
        {
            var review = await ctx.Reviews
                .FirstOrDefaultAsync(x => x.ReviewID == request.ReviewID, cancellationToken);

            if (review == null)
            {
                throw new MarketNotFoundException($"Review with ID {request.ReviewID} was not found.");
            }

            if (review.IsDeleted)
            {
                throw new MarketNotFoundException("Review is already deleted.");
            }

            if (review.UserID != user.UserId)
            {
                throw new MarketUnauthorizedException("You can delete only your own reviews.");
            }

            review.IsDeleted = true;
            review.UpdatedAtUTC = DateTime.UtcNow;

            await ctx.SaveChangesAsync(cancellationToken);
        }
    }
}
