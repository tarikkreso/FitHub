namespace FitHub.Application.Modules.Communication.Messages.Queries.List;

public sealed class ListMessagesQuery : IRequest<IReadOnlyList<MessageDto>>
{
    public int ChatId { get; init; }
}
