using FitHub.Application.Modules.Auth.Commands.Login;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity; 
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Auth.Commands.ExternalLogin
{
    public sealed class ExternalLoginCommandHandler(
     IAppDbContext ctx,
     IJwtTokenService jwtService,
     IConfiguration config,
     HttpClient httpClient,
     IPasswordHasher<Domain.Entities.Identity.Users> hasher)
     : IRequestHandler<ExternalLoginCommand, LoginCommandDto>
    {
        public async Task<LoginCommandDto> Handle(ExternalLoginCommand request, CancellationToken ct)
        {
            string email = string.Empty;
            string firstName = string.Empty;
            string lastName = string.Empty;
            var googleClientId = config["Authentication:GoogleClientId"];

            if (request.Provider.Equals("Google", StringComparison.OrdinalIgnoreCase))
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { googleClientId }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken, settings);

                email = payload.Email;
                firstName = payload.GivenName;
                lastName = payload.FamilyName;
            }
            else if (request.Provider.Equals("Facebook", StringComparison.OrdinalIgnoreCase))
            {
                var fbResponse = await httpClient.GetAsync($"https://graph.facebook.com/me?fields=email,first_name,last_name&access_token={request.IdToken}", ct);
                if (!fbResponse.IsSuccessStatusCode)
                {
                    throw new MarketUnauthorizedException("Invalid Facebook token.");
                }

                var fbData = await fbResponse.Content.ReadAsStringAsync(ct);
                using var doc = JsonDocument.Parse(fbData);

                email = doc.RootElement.GetProperty("email").GetString()!;
                firstName = doc.RootElement.GetProperty("first_name").GetString()!;
                lastName = doc.RootElement.GetProperty("last_name").GetString()!;
            }
            else
            {
                throw new MarketBusinessRuleException("auth.provider_unsupported", "Unknown external login provider.", statusCode: 400);
            }

            email = email.Trim().ToLowerInvariant();
            firstName = firstName.Trim();
            lastName = lastName?.Trim() ?? string.Empty;

            var user = await ctx.Users.FirstOrDefaultAsync(u => !u.IsDeleted && u.Email == email, ct);

            if (user == null)
            {
                var randomPassword = Guid.NewGuid().ToString() + "A1!";

                user = new Domain.Entities.Identity.Users
                {
                    Email = email,
                    Name = firstName,
                    Surname = lastName,
                    PasswordHash = string.Empty,
                    RoleID = 1,
                    CenterID = 1,
                    Gender = true, 
                    Status = "Active",
                    IsDeleted = false
                };
                user.PasswordHash = hasher.HashPassword(user, randomPassword);

                ctx.Users.Add(user);
                
                // Save user immediately so database assigns UserID
                // koji nam je potreban ispod za RefreshTokenEntity
                await ctx.SaveChangesAsync(ct); 
            }

            var tokens = jwtService.IssueTokens(user);

            // 1. FIXED: Identical logic as in LoginCommandHandler
            ctx.RefreshTokens.Add(new RefreshTokenEntity
            {
                TokenHash = tokens.RefreshTokenHash,
                ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc,
                UserId = user.UserID
            });

            await ctx.SaveChangesAsync(ct);

            return new LoginCommandDto
            {
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshTokenRaw, 
                ExpiresAtUtc = tokens.AccessTokenExpiresAtUtc
            };
        }
    }
}
