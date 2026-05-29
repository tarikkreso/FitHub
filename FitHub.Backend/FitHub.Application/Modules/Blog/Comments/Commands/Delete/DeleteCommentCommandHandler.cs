using FitHub.Application.Abstractions;
using FitHub.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FitHub.Application.Modules.Blog.Comments.Commands.Delete;

public sealed class DeleteCommentCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteCommentCommand, Unit>
{
    public async Task<Unit> Handle(DeleteCommentCommand request, CancellationToken ct)
    {
        var entity = await ctx.Comments.FirstOrDefaultAsync(c => c.CommentID == request.Id && !c.IsDeleted, ct);
        if (entity is null)
            throw new MarketNotFoundException($"Comment (ID={request.Id}) doesn't exist.");

        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");
        if (currentUser.RoleId != 3 && entity.UserID != currentUser.UserId.Value)
            throw new MarketUnauthorizedException("You cannot delete this comment.");

        entity.IsDeleted = true;
        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
