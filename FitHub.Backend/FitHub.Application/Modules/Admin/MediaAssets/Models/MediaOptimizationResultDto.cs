namespace FitHub.Application.Modules.Admin.MediaAssets.Models;

/// <summary>Outcome of a media optimization run.</summary>
public sealed record MediaOptimizationResultDto(
    int Inspected,
    int Optimized,
    int MetadataFixed,
    int MissingRemoved,
    long BytesSaved);
