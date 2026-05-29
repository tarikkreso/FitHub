namespace FitHub.Application.Modules.Admin.MediaAssets.Commands.Delete;

public sealed class DeleteMediaAssetCommandValidator : AbstractValidator<DeleteMediaAssetCommand>
{
    public DeleteMediaAssetCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
