using FitHub.Application.Abstractions;

namespace FitHub.Tests;

/// <summary>Simple test double for the authenticated user.</summary>
public sealed class FakeAppCurrentUser : IAppCurrentUser
{
    public int? UserId { get; init; }
    public string? Email { get; init; }
    public int? CenterId { get; init; }
    public int? RoleId { get; init; }
}
