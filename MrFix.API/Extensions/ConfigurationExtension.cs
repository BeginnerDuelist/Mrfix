using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MrFix.Shared.Settings;

namespace MrFix.API.Extensions;

public static class ConfigurationExtension
{
    public static IServiceCollection AddApplicationConfiguration(
        this IServiceCollection services,
        IConfiguration configuration, AppSettings appSettings)
    {
        if (appSettings.Jwt == null || string.IsNullOrWhiteSpace(appSettings.Jwt.Key) || appSettings.Jwt.Key.Length < 32)
        {
            throw new InvalidOperationException("JWT signing key is missing or too short. Update configuration with a secure key of at least 32 characters.");
        }

        services.Configure<JwtSettings>(options =>
        {
            options.Key = appSettings.Jwt.Key;
            options.Issuer = appSettings.Jwt.Issuer;
            options.Audience = appSettings.Jwt.Audience;
            options.ExpiryMinutes = appSettings.Jwt.ExpiryMinutes;
        });

        services.AddSingleton(appSettings);

        return services;
    }

    public static AppSettings GetAppSettings(this IConfiguration configuration)
    {
        AppSettings appSettings = new AppSettings();
        configuration.GetSection("AppSettings").Bind(appSettings);
         
        return appSettings;
    }
}
