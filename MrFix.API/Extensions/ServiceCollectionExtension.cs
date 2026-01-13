using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MrFix.Services.Services.AuthService;
using MrFix.Services.Services.CategoryService;
using MrFix.Services.Services.CompanyService;
using MrFix.Services.Services.FAQService;
using MrFix.Services.Services.FavoriteService;
using MrFix.Services.Services.JobRequestService;
using MrFix.Services.Services.LocationService;
using MrFix.Services.Services.OAuthCallbackService;
using MrFix.Services.Services.JwtTokenService;
using MrFix.Services.Services.PermissionService;
using MrFix.Services.Services.ProfessionalService;
using MrFix.Services.Services.QuoteService;
using MrFix.Services.Services.QuoteResponseService;
using MrFix.Services.Services.RefreshTokenService;
using MrFix.Services.Services.ReviewService;
using MrFix.Services.Services.RoleService;
using MrFix.Services.Services.TranslationService;
using MrFix.Services.Services.UserContextService;
using MrFix.Services.Services.CompanyContextService;
using MrFix.Services.Services.UserService;
using MrFix.Shared.Services;
using MrFix.Services.Services.CacheService;
using MrFix.Services.Services.LoggingService;
using MrFix.Services.Services.LogService;
using MrFix.Services.Services.SubscriptionService;
using MrFix.Services.Services.UsageLimitService;

namespace MrFix.API.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICacheService, MemoryCacheService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IOAuthCallbackService, OAuthCallbackService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddSingleton<TranslationService>();
        services.AddScoped<IUserContextService, UserContextService>();
        services.AddScoped<ICompanyContextService, CompanyContextService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IFaqService, FaqService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddScoped<IQuoteResponseService, QuoteResponseService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IProfessionalService, ProfessionalService>();
        services.AddScoped<IJobRequestService, JobRequestService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<ILogService, LogService>();
        services.AddScoped<IPermissionService, PermissionService>();

        // Monetization services
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IUsageLimitService, UsageLimitService>();

        services.AddHttpContextAccessor();

        return services;
    }

    public static IServiceCollection AddDatabaseLogging(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<LogQueue>();
        services.AddHostedService<DatabaseLoggerBackgroundService>();

        services.AddSingleton<Microsoft.Extensions.Logging.ILoggerProvider>(serviceProvider =>
        {
            LogQueue logQueue = serviceProvider.GetRequiredService<LogQueue>();
            IHttpContextAccessor httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
            return new HttpContextLoggerProvider(logQueue, httpContextAccessor, configuration);
        });

        return services;
    }
}
