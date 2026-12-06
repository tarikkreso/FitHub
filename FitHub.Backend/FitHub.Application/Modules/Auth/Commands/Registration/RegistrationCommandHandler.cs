using FitHub.Application.Common.Interfaces;
using FitHub.Application.Modules.Auth.AccountTokens;
using FitHub.Application.Modules.Auth.Commands.Login;
using FitHub.Shared.Constants;
using FitHub.Domain.Entities.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Auth.Commands.Registration
{
    public sealed class RegistrationCommandHandler(
    IAppDbContext ctx,
    IJwtTokenService jwt,
    IPasswordHasher<FitHub.Domain.Entities.Identity.Users> hasher,
    IValidator<RegistrationCommandDto> validator,
    ICaptchaService captchaService,
    TimeProvider clock)
    : IRequestHandler<RegistrationCommand, LoginCommandDto> {

        public async Task<LoginCommandDto> Handle(RegistrationCommand request, CancellationToken ct)
        {
            var validationResult = await validator.ValidateAsync(request.Dto, ct);
            if(!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var isCaptchaValid = await captchaService.VerifyAsync(request.Dto.CaptchaToken);
            if (!isCaptchaValid)
            {
                throw new MarketBusinessRuleException("auth.captcha_failed", "CAPTCHA verification failed.", statusCode: 400);
            }

            var email = request.Dto.Email.Trim().ToLowerInvariant();

            var existingUser = await ctx.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => !u.IsDeleted && u.Email == email, ct);
            if (existingUser != null)
                throw new MarketConflictException("Email is already in use.");

            var user = new Domain.Entities.Identity.Users
            {
                Name = request.Dto.Name.Trim(),
                Surname = request.Dto.Surname.Trim(),
                Email = email,
                PasswordHash = string.Empty,
                Gender = request.Dto.Gender,
                CenterID = request.Dto.CenterID,
                PhoneNumber = request.Dto.PhoneNumber?.Trim(),
                Address = request.Dto.Address?.Trim(),
                Status = "Active",
                RoleID = RoleIds.User,
                IsDeleted = false
            };
            user.PasswordHash = hasher.HashPassword(user, request.Dto.Password);

            ctx.Users.Add(user);

            if (!string.IsNullOrWhiteSpace(request.Dto.InviteToken))
            {
                var inviteHash = AccountToken.Hash(request.Dto.InviteToken.Trim());
                var invite = await ctx.UserTokens.FirstOrDefaultAsync(t =>
                    t.TokenHash == inviteHash && t.Purpose == AccountToken.Invite && t.UsedAtUtc == null, ct);
                if (invite != null)
                    invite.UsedAtUtc = clock.GetUtcNow().UtcDateTime;
            }

            // Queue the welcome email; the "email-queue" background process delivers it.
            ctx.OutboundEmails.Add(new OutboundEmail
            {
                ToAddress = user.Email,
                Subject = "Welcome to FitHub",
                Body =
                    $"Hi {user.Name},{Environment.NewLine}{Environment.NewLine}" +
                    $"Your FitHub account has been created. You can now browse fitness plans and book sessions at your center.{Environment.NewLine}{Environment.NewLine}" +
                    "See you at the gym!",
                Status = OutboundEmail.StatusPending,
                CreatedAtUtc = clock.GetUtcNow().UtcDateTime
            });

            await ctx.SaveChangesAsync(ct);

            var tokens = jwt.IssueTokens(user);
            ctx.RefreshTokens.Add(new RefreshTokenEntity
            {
                TokenHash = tokens.RefreshTokenHash,
                ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
                UserId = user.UserID
            });
            await ctx.SaveChangesAsync(ct);

            return LoginCommandDto.Create(tokens, user);
        }
    }
}
