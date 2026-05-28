using FitHub.Application.Modules.Communication.Chats.Queries.List;
using FitHub.Application.Modules.Communication.Chats.Commands.FindOrCreate;
using FitHub.Application.Modules.Communication.Messages.Commands.MarkRead;
using FitHub.Application.Modules.Communication.Messages.Commands.Send;
using FitHub.Application.Modules.Communication.Messages.Queries.List;
using FitHub.Application.Modules.Users.Queries.List;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class MessagesController(ISender sender) : ControllerBase
{
    [HttpGet("chats")]
    public async Task<ActionResult<IReadOnlyList<ChatListItemDto>>> Chats(CancellationToken ct)
    {
        return Ok(await sender.Send(new ListChatsQuery(), ct));
    }

    [HttpGet("users")]
    public async Task<ActionResult<PageResult<ListUsersQueryDto>>> Users([FromQuery] ListUsersQuery query, CancellationToken ct)
    {
        return Ok(await sender.Send(new ListUsersQuery
        {
            Search = query.Search,
            Paging = query.Paging,
            ExcludeRoleId = 3,
            ActiveOnly = true,
            ChatEligibleOnly = true
        }, ct));
    }

    [HttpPost("chats")]
    public async Task<ActionResult<ChatListItemDto>> FindOrCreateChat(FindOrCreateChatCommand command, CancellationToken ct)
    {
        return Ok(await sender.Send(command, ct));
    }

    [HttpGet("chats/{chatId:int}")]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> Messages(int chatId, CancellationToken ct)
    {
        return Ok(await sender.Send(new ListMessagesQuery { ChatId = chatId }, ct));
    }

    [HttpPost("chats/{chatId:int}")]
    public async Task<ActionResult<MessageDto>> Send(int chatId, SendChatMessageCommand command, CancellationToken ct)
    {
        var sent = await sender.Send(new SendChatMessageCommand { ChatId = chatId, Content = command.Content }, ct);
        return Ok(sent);
    }

    [HttpPost("chats/{chatId:int}/read")]
    public async Task<ActionResult<object>> MarkRead(int chatId, CancellationToken ct)
    {
        var count = await sender.Send(new MarkChatMessagesReadCommand { ChatId = chatId }, ct);
        return Ok(new { count });
    }
}
