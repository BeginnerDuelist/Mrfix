namespace MrFix.Repositories_.Data;

using System.Reflection;
using Microsoft.EntityFrameworkCore;
using MrFix.Shared.Models.Tables;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ProfessionalProfile> ProfessionalProfiles => Set<ProfessionalProfile>();
    public DbSet<ProfessionalService> ProfessionalServices => Set<ProfessionalService>();
    public DbSet<ServiceArea> ServiceAreas => Set<ServiceArea>();
    public DbSet<VerificationDocument> VerificationDocuments => Set<VerificationDocument>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<JobRequest> JobRequests => Set<JobRequest>();
    public DbSet<JobRequestAttachment> JobRequestAttachments => Set<JobRequestAttachment>();
    public DbSet<QuoteResponse> QuoteResponses => Set<QuoteResponse>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewAttachment> ReviewAttachments => Set<ReviewAttachment>();
    public DbSet<ReviewHelpfulVote> ReviewHelpfulVotes => Set<ReviewHelpfulVote>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Locality> Localities => Set<Locality>();
    public DbSet<FAQ> FAQs => Set<FAQ>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<QuoteAddress> QuoteAddresses => Set<QuoteAddress>();
    public DbSet<Log> Logs => Set<Log>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserCompanyRole> UserCompanyRoles => Set<UserCompanyRole>();
    public DbSet<UserPermissionRestriction> UserPermissionRestrictions => Set<UserPermissionRestriction>();
    
    // Monetization tables
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<UsageLimit> UsageLimits => Set<UsageLimit>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PremiumFeature> PremiumFeatures => Set<PremiumFeature>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
