using Microsoft.Extensions.DependencyInjection;
using MrFix.Repositories_.Repositories.CategoryRepository;
using MrFix.Repositories_.Repositories.CompanyRepository;
using MrFix.Repositories_.Repositories.FAQRepository;
using MrFix.Repositories_.Repositories.FavoriteRepository;
using MrFix.Repositories_.Repositories.JobRequestRepository;
using MrFix.Repositories_.Repositories.LocationRepository;
using MrFix.Repositories_.Repositories.PermissionRepository;
using MrFix.Repositories_.Repositories.ProfessionalRepository;
using MrFix.Repositories_.Repositories.QuoteRepository;
using MrFix.Repositories_.Repositories.QuoteResponseRepository;
using MrFix.Repositories_.Repositories.RefreshTokenRepository;
using MrFix.Repositories_.Repositories.ReviewRepository;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using MrFix.Repositories_.Repositories.UserRepository;
using MrFix.Repositories_.Repositories.SubscriptionPlanRepository;
using MrFix.Repositories_.Repositories.SubscriptionRepository;
using MrFix.Repositories_.Repositories.UsageLimitRepository;
using MrFix.Repositories_.Repositories.PaymentRepository;

namespace MrFix.API.Extensions;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFaqRepository, FaqRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IQuoteRepository, QuoteRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IProfessionalRepository, ProfessionalRepository>();
        services.AddScoped<IJobRequestRepository, JobRequestRepository>();
        services.AddScoped<IQuoteResponseRepository, QuoteResponseRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Monetization repositories
        services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IUsageLimitRepository, UsageLimitRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();

        return services;
    }
}
