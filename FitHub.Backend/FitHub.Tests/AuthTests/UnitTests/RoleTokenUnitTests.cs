using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FitHub.Application.Modules.Auth.Commands.Login;
using FitHub.Domain.Entities.Identity;
using FitHub.Infrastructure.Common;
using FitHub.Shared.Constants;
using FitHub.Shared.Options;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.AuthTests.UnitTests;

public class RoleTokenUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 10, 0, 0, TimeSpan.Zero);

    private static JwtTokenService CreateService() => new(
        Options.Create(new JwtOptions
        {
            Issuer = "fithub-tests",
            Audience = "fithub-tests",
            Key = "unit-test-signing-key-with-at-least-32-chars",
            AccessTokenMinutes = 20,
            RefreshTokenDays = 14
        }),
        new FakeTimeProvider(Now));

    private static Users NewUser(int roleId) => new()
    {
        UserID = 42,
        Name = "Test",
        Surname = "User",
        CenterID = 2,
        Gender = true,
        Email = "test@test.com",
        PasswordHash = "hash",
        Status = "Active",
        RoleID = roleId,
        IsDeleted = false
    };

    [Theory]
    [InlineData(RoleIds.User, RoleNames.Employee)]
    [InlineData(RoleIds.Manager, RoleNames.Manager)]
    [InlineData(RoleIds.Admin, RoleNames.Admin)]
    public void IssueTokens_ShouldContainRoleClaims(int roleId, string expectedRole)
    {
        var tokens = CreateService().IssueTokens(NewUser(roleId));
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(tokens.AccessToken);

        Assert.Equal(expectedRole, jwt.Claims.Single(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal(roleId.ToString(), jwt.Claims.Single(c => c.Type == "RoleId").Value);
    }

    [Fact]
    public void LoginDto_ShouldReturnRoleAndAccessTokenExpiry()
    {
        var tokens = CreateService().IssueTokens(NewUser(RoleIds.Manager));

        var dto = LoginCommandDto.Create(tokens, NewUser(RoleIds.Manager));

        Assert.Equal(RoleNames.Manager, dto.Role);
        Assert.Equal(42, dto.UserId);
        Assert.Equal(2, dto.CenterId);
        Assert.Equal(Now.UtcDateTime.AddMinutes(20), dto.ExpiresAtUtc);
    }
}
