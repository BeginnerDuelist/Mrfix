using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using MrFix.Shared.Settings;
using MrFix.Services.Services.OAuthCallbackService;

namespace MrFix.API.Extensions;

public static class GoogleAuthenticationExtension
{
    public static AuthenticationBuilder AddGoogleAuthentication(
        this AuthenticationBuilder builder,
        AppSettings appSettings,
        string frontendUrl = "http://localhost:5173")
    {
        return builder.AddGoogle(options =>
        {
            options.ClientId = appSettings.GoogleCalendarCredentials?.ClientId;
            options.ClientSecret = appSettings.GoogleCalendarCredentials?.ClientSecret;
            options.SaveTokens = true;
            options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.CallbackPath = "/api/oauth/google/callback";
            options.Events.OnRedirectToAuthorizationEndpoint = context => 
            {   
                string uri = context.RedirectUri;
                
                if (!uri.Contains("prompt="))
                {
                    uri += "&prompt=select_account";
                }

                context.Response.Redirect(uri);
                return Task.CompletedTask;
            };

            options.Events.OnTicketReceived = async context =>
            {
                using IServiceScope scope = context.HttpContext.RequestServices.CreateScope();
                IOAuthCallbackService callbackService = scope.ServiceProvider.GetRequiredService<IOAuthCallbackService>();

                string? deviceInfo = context.Request.Headers.UserAgent.ToString();
                string? ipAddress = context.HttpContext.Connection.RemoteIpAddress?.ToString();

                OAuthCallbackResult result = await callbackService.ProcessCallbackAsync(
                    context.Principal!, 
                    "google", 
                    deviceInfo, 
                    ipAddress, 
                    CancellationToken.None);

                if (!result.Success || result.AuthData is null)
                {
                    context.Response.Redirect($"{frontendUrl}/auth/callback?provider=google&error={result.ErrorCode}");
                    context.HandleResponse();
                    return;
                }

                await context.HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    context.Principal!,
                    context.Properties);

                // Return the access token and refresh token in the redirect URL
                string redirectUrl = $"{frontendUrl}/auth/callback?provider=google&success=true" +
                    $"&accessToken={Uri.EscapeDataString(result.AuthData.AccessToken)}" +
                    $"&refreshToken={Uri.EscapeDataString(result.AuthData.RefreshToken)}" +
                    $"&email={Uri.EscapeDataString(result.AuthData.User.Email)}" +
                    $"&name={Uri.EscapeDataString(result.AuthData.User.FullName)}";
                context.Response.Redirect(redirectUrl);
                context.HandleResponse();
            };

            options.Events.OnRemoteFailure = context =>
            {
                context.Response.Redirect($"{frontendUrl}/auth/callback?provider=google&error=authentication_failed");
                context.HandleResponse();
                return Task.CompletedTask;
            };
        });
    }
}
