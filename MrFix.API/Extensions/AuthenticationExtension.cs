using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MrFix.Shared.Settings;

namespace MrFix.API.Extensions;

public static class AuthenticationExtension
{
    public static AuthenticationBuilder AddApplicationAuthentication(
        this IServiceCollection services,
        AppSettings appSettings,
        string frontendUrl = "http://localhost:5173")
    {
        JwtSettings jwtSettings = appSettings.Jwt;
        byte[] key = Encoding.UTF8.GetBytes(jwtSettings.Key);

        return services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; // Return 401 for API, not redirect to Google
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            })
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.LoginPath = "/api/auth/login";
                options.AccessDeniedPath = "/api/auth/access-denied";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(jwtSettings.ExpiryMinutes);
                options.SlidingExpiration = true;
            })
            .AddGoogleAuthentication(appSettings, frontendUrl)
            .AddFacebookAuthentication(appSettings, frontendUrl);
    }
}
