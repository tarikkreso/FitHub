namespace FitHub.Application.Modules.Training.ProgressPhotos;

public static class ProgressPhotoPoses
{
    public static readonly string[] All = ["Front", "Side", "Back", "Other"];
    public static readonly string[] ImageTypes = ["image/jpeg", "image/png", "image/webp"];
    public const long MaxBytes = 10 * 1024 * 1024;
}
