namespace FitHub.Application.Modules.Admin.MediaAssets.Commands.Delete;

public sealed record DeleteMediaAssetCommand(string Id) : IRequest<Unit>;
