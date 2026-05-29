using FitHub.Application.Modules.Admin.MediaAssets.Models;

namespace FitHub.Application.Modules.Admin.MediaAssets.Commands.Upload;

public sealed record UploadMediaAssetCommand(
    Stream Content,
    string FileName,
    string ContentType,
    long SizeBytes,
    string? Category) : IRequest<MediaAssetDto>;
