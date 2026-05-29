namespace FitHub.Application.Modules.Admin.MediaAssets.Queries.Content;

public sealed class GetMediaAssetContentQueryValidator : AbstractValidator<GetMediaAssetContentQuery>
{
    public GetMediaAssetContentQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
