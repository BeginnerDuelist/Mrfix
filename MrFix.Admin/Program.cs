using Microsoft.EntityFrameworkCore;
using MrFix.Repositories_.Data;
using MrFix.Repositories_.Repositories.CategoryRepository;
using MrFix.Repositories_.Repositories.FAQRepository;
using MrFix.Repositories_.Repositories.LocationRepository;
using MrFix.Repositories_.Repositories.PermissionRepository;
using MrFix.Repositories_.Repositories.RoleRepository;
using MrFix.Repositories_.Repositories.UnitOfWork;
using MrFix.Repositories_.Repositories.UserRepository;
using MrFix.Repositories_.Repositories.SubscriptionPlanRepository;
using MrFix.Repositories_.Repositories.SubscriptionRepository;
using MrFix.Repositories_.Repositories.UsageLimitRepository;
using MrFix.Repositories_.Repositories.PaymentRepository;
using MrFix.Services.Services.CacheService;
using MrFix.Services.Services.CategoryService;
using MrFix.Services.Services.FAQService;
using MrFix.Services.Services.FileStorageService.Extensions;
using MrFix.Services.Services.LocationService;
using MrFix.Services.Services.LogService;
using MrFix.Services.Services.PermissionService;
using MrFix.Services.Services.RoleService;
using MrFix.Services.Services.UserService;
using MrFix.Services.Services.SubscriptionService;
using MrFix.Services.Services.UsageLimitService;
using MrFix.Shared.Middleware;
using MrFix.Shared.Services;
using MrFix.Shared.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString)
           .EnableSensitiveDataLogging()
           .EnableDetailedErrors();
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IFaqRepository, FaqRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();

// Monetization repositories
builder.Services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IUsageLimitRepository, UsageLimitRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IFaqService, FaqService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<ILogService, LogService>();

// Monetization services
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IUsageLimitService, UsageLimitService>();


builder.Services.AddMemoryCache();

var appSettings = new AppSettings
{
    ConnectionStrings = new ConnectionStrings
    {
        DefaultConnection = connectionString ?? string.Empty
    },
    BlobStorage = new BlobStorageSettings
    {
        ServiceUri = builder.Configuration["BlobStorage:ServiceUri"] ?? string.Empty,
        ConnectionString = builder.Configuration["BlobStorage:ConnectionString"] ?? string.Empty
    },
    Cache = new CacheSettings
    {
        DefaultExpirationMinutes = 30
    }
};
builder.Services.Configure<CacheSettings>(options =>
{
    options.DefaultExpirationMinutes = appSettings.Cache.DefaultExpirationMinutes;
});

builder.Services.AddScoped<ICacheService, MemoryCacheService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddCloudFileStorage(appSettings);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
