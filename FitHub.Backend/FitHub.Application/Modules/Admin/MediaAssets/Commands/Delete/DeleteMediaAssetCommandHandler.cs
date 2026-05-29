using FitHub.Application.Modules.Admin.MediaAssets.Services;

namespace FitHub.Application.Modules.Admin.MediaAssets.Commands.Delete;

public sealed class DeleteMediaAssetCommandHandler(IMediaAssetStorage storage)
    : IRequestHandler<DeleteMediaAssetCommand, Unit>
{
    public async Task<Unit> Handle(DeleteMediaAssetCommand request, CancellationToken ct)
    {
        await storage.DeleteAsync(request.Id, ct);
        return Unit.Value;
    }
}
