using FitHub.Application.Abstractions;
using FitHub.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FitHub.Application.Modules.Blog.Reactions.Commands.Delete;

public sealed class DeleteReactionCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteReactionCommand, Unit>
{
    public async Task<Unit> Handle(DeleteReactionCommand request, CancellationToken ct)
    {
        var entity = await ctx.Reactions.FirstOrDefaultAsync(r => r.ReactionID == request.Id && !r.IsDeleted, ct);
        if (entity is null)
            throw new MarketNotFoundException($"Reaction (ID={request.Id}) doesn't exist.");

        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");
        if (currentUser.RoleId != 3 && entity.UserID != currentUser.UserId.Value)
            throw new MarketUnauthorizedException("You cannot delete this reaction.");

        entity.IsDeleted = true;
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
