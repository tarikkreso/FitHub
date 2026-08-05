namespace FitHub.Application.Modules.Communication.Users.Queries.List;

/// <summary>
/// Minimal user projection for the chat conversation picker.
/// Deliberately excludes contact and profile data (email, address, phone,
/// gender, status, center) that the picker does not need.
/// </summary>
public sealed class ChatEligibleUserDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Surname { get; init; }
    public int RoleID { get; init; }
}
