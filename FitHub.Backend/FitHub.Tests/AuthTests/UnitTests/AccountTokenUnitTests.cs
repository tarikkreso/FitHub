using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Auth.AccountTokens;
using FitHub.Application.Modules.Auth.AccountTokens.Commands.ForgotPassword;
using FitHub.Application.Modules.Auth.AccountTokens.Commands.Invite;
using FitHub.Application.Modules.Auth.AccountTokens.Commands.ResetPassword;
using FitHub.Application.Modules.Auth.AccountTokens.Queries.MyInvites;
using FitHub.Domain.Entities.Identity;
using FitHub.Shared.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.AuthTests.UnitTests;

public class AccountTokenUnitTests
{
    private static readonly IOptions<AccountTokenOptions> Settings = Options.Create(new AccountTokenOptions
    {
        PasswordResetMinutes = 60,
        InviteDays = 7,
        InvitesPerDay = 2,
        FrontendBaseUrl = "http://frontend.test"
    });

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var ctx = new DatabaseContext(options, new FakeTimeProvider());
        ctx.Users.Add(new Users
        {
            UserID = 1,
            Name = "Ana",
            Surname = "Anic",
            CenterID = 1,
            Gender = false,
            Email = "ana@test.com",
            PasswordHash = "old-hash",
            Status = "Active",
            RoleID = 1,
            TokenVersion = 0,
            IsDeleted = false
        });
        ctx.SaveChanges();
        return ctx;
    }

    private static UserTokens NewResetToken(string raw, DateTime expiresAt) => new()
    {
        UserID = 1,
        Email = "ana@test.com",
        Purpose = AccountToken.PasswordReset,
        TokenHash = AccountToken.Hash(raw),
        CreatedAtUtc = expiresAt.AddHours(-1),
        ExpiresAtUtc = expiresAt
    };

    [Fact]
    public async Task ForgotPassword_ForUnknownEmail_ShouldDoNothing()
    {
        using var ctx = CreateContext();

        await new ForgotPasswordCommandHandler(ctx, new FakeTimeProvider(), Settings)
            .Handle(new ForgotPasswordCommand { Email = "nobody@test.com" }, CancellationToken.None);

        Assert.Empty(ctx.UserTokens);
        Assert.Empty(ctx.OutboundEmails);
    }

    [Fact]
    public async Task ForgotPassword_ShouldStoreHashedTokenAndQueueEmail()
    {
        using var ctx = CreateContext();

        await new ForgotPasswordCommandHandler(ctx, new FakeTimeProvider(), Settings)
            .Handle(new ForgotPasswordCommand { Email = " ANA@test.com " }, CancellationToken.None);

        var token = await ctx.UserTokens.SingleAsync();
        var email = await ctx.OutboundEmails.SingleAsync();
        Assert.Equal(AccountToken.PasswordReset, token.Purpose);
        Assert.Contains("http://frontend.test/auth/reset-password?token=", email.Body);
        Assert.DoesNotContain(token.TokenHash, email.Body);
    }

    [Fact]
    public async Task ResetPassword_WithValidToken_ShouldChangePasswordOnce()
    {
        using var ctx = CreateContext();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 6, 10, 0, 0, TimeSpan.Zero));
        ctx.UserTokens.Add(NewResetToken("abc", clock.GetUtcNow().UtcDateTime.AddMinutes(30)));
        await ctx.SaveChangesAsync();
        var handler = new ResetPasswordCommandHandler(ctx, clock, new PasswordHasher<Users>());

        await handler.Handle(new ResetPasswordCommand { Token = "abc", NewPassword = "NewPass1!" }, CancellationToken.None);

        var user = await ctx.Users.SingleAsync();
        Assert.NotEqual("old-hash", user.PasswordHash);
        Assert.Equal(1, user.TokenVersion);
        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(new ResetPasswordCommand { Token = "abc", NewPassword = "Another1!" }, CancellationToken.None));
    }

    [Fact]
    public async Task ResetPassword_WithExpiredToken_ShouldFail()
    {
        using var ctx = CreateContext();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 12, 6, 10, 0, 0, TimeSpan.Zero));
        ctx.UserTokens.Add(NewResetToken("old", clock.GetUtcNow().UtcDateTime.AddMinutes(-1)));
        await ctx.SaveChangesAsync();

        await Assert.ThrowsAsync<MarketBusinessRuleException>(() => new ResetPasswordCommandHandler(ctx, clock, new PasswordHasher<Users>())
            .Handle(new ResetPasswordCommand { Token = "old", NewPassword = "NewPass1!" }, CancellationToken.None));
    }

    [Fact]
    public async Task Invite_ShouldRejectExistingUser_AndRespectDailyLimit()
    {
        using var ctx = CreateContext();
        var handler = new InviteFriendCommandHandler(ctx, new FakeAppCurrentUser { UserId = 1 }, new FakeTimeProvider(), Settings);

        await Assert.ThrowsAsync<MarketConflictException>(() =>
            handler.Handle(new InviteFriendCommand { Email = "ana@test.com" }, CancellationToken.None));

        await handler.Handle(new InviteFriendCommand { Email = "friend1@test.com" }, CancellationToken.None);
        await handler.Handle(new InviteFriendCommand { Email = "friend2@test.com", Message = "Join me!" }, CancellationToken.None);
        await Assert.ThrowsAsync<MarketBusinessRuleException>(() =>
            handler.Handle(new InviteFriendCommand { Email = "friend3@test.com" }, CancellationToken.None));

        var invites = await new ListMyInvitesQueryHandler(ctx, new FakeAppCurrentUser { UserId = 1 }, new FakeTimeProvider())
            .Handle(new ListMyInvitesQuery(), CancellationToken.None);
        Assert.Equal(2, invites.Count);
        Assert.All(invites, i => Assert.Equal("Pending", i.Status));
        Assert.Contains(await ctx.OutboundEmails.Select(e => e.Body).ToListAsync(), b => b.Contains("Join me!"));
    }
}
