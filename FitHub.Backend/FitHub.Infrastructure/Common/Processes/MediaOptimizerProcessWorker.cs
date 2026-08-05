using FitHub.Application.Modules.Admin.MediaAssets.Services;
using FitHub.Application.Modules.Admin.System.Processes;

namespace FitHub.Infrastructure.Common.Processes;

/// <summary>
/// Re-encodes oversized images in the media library and repairs manifest metadata.
/// </summary>
public sealed class MediaOptimizerProcessWorker(IMediaAssetStorage storage) : ISystemProcessWorker
{
    public string Key => "media-optimizer";

    public async Task<string> ExecuteAsync(CancellationToken ct)
    {
        var result = await storage.OptimizeAsync(ct);

        if (result.Inspected == 0)
            return "Media library is empty; nothing to optimize.";

        var savedKb = result.BytesSaved / 1024;
        return $"Inspected {result.Inspected} asset(s): {result.Optimized} re-encoded ({savedKb} KB saved), " +
               $"{result.MetadataFixed} metadata entr(ies) corrected, {result.MissingRemoved} missing file(s) removed.";
    }
}
