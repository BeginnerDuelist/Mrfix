using Microsoft.Extensions.DependencyInjection;

namespace MrFix.API.Extensions;

public static class CorsExtension
{
    public static IServiceCollection AddApplicationCors(this IServiceCollection services)
    {
        return services.AddCors(options =>
        {
            options.AddPolicy("FrontendClient", policy =>
                policy
                    .WithOrigins(
                        "http://localhost:5173",
                        "http://localhost:5174",
                        "https://localhost:5173",
                        "https://localhost:5174")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
        });
    }
}
