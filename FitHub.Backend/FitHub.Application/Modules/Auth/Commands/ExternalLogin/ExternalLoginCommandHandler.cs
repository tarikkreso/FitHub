using FitHub.Application.Modules.Auth.Commands.Login;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;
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
     HttpClient httpClient)
     : IRequestHandler<ExternalLoginCommand, LoginCommandDto>
    {
       

        public async Task<LoginCommandDto> Handle(ExternalLoginCommand request, CancellationToken ct)
        {
            string email = string.Empty;
            string firstName = string.Empty;
            string lastName = string.Empty;
            var googleClientId = config["Authentication:GoogleClientId"];

            // 1. VALIDACIJA TOKENA 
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
                if (!fbResponse.IsSuccessStatusCode) throw new UnauthorizedAccessException("Nevalidan Facebook token.");

                var fbData = await fbResponse.Content.ReadAsStringAsync(ct);
                using var doc = JsonDocument.Parse(fbData);

                email = doc.RootElement.GetProperty("email").GetString()!;
                firstName = doc.RootElement.GetProperty("first_name").GetString()!;
                lastName = doc.RootElement.GetProperty("last_name").GetString()!;
            }
            else
            {
                throw new ArgumentException("Nepoznat provider.");
            }

            // 2. PROVJERA U BAZI
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

            // 3. REGISTRACIJA (Ako korisnik ne postoji)
            if (user == null)
            {
                var hasher = new PasswordHasher<MarketUserEntity>();
                var randomPassword = Guid.NewGuid().ToString() + "A1!";

                user = new Domain.Entities.Identity.Users
                {
                    Email = email,
                    Name = firstName,
                    Surname = lastName ?? "",
                    PasswordHash = hasher.HashPassword(null!, randomPassword),
                    RoleID = 1,
                    CenterID = 1,
                    Gender = true,
                    Status = "Active",
                    IsDeleted = false
                };

                ctx.Users.Add(user);
            }

            // 4. GENERISANJE TVOJIH TOKENA PREKO IJwtTokenService
            var tokenPair = jwtService.IssueTokens(user);

            await ctx.SaveChangesAsync(ct);

            // 5. VRAĆANJE DTO-a ANGULARU
            return new LoginCommandDto
            {
                AccessToken = tokenPair.AccessToken,
                RefreshToken = tokenPair.RefreshTokenRaw, 
                ExpiresAtUtc = tokenPair.AccessTokenExpiresAtUtc
            };
        }
    }
}
