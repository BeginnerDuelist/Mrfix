using Microsoft.EntityFrameworkCore;
using MrFix.API.Extensions;
using MrFix.Repositories_.Data;
using MrFix.Services.Services.FileStorageService.Extensions;
using MrFix.Shared.Filters;
using MrFix.Shared.Settings;
using MrFix.Shared.Utils;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

AppSettings appSettings = builder.Configuration.GetAppSettings();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(appSettings.ConnectionStrings.DefaultConnection)
           .EnableSensitiveDataLogging()
           .EnableDetailedErrors()
           .AddInterceptors(
               new SqlCommandInterceptor(),
               new TransactionInterceptor());
});

builder.Services.AddMemoryCache();

// Enable session for CompanyContextService and UserContextService
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.None;
    options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
});

builder.Services.AddApplicationConfiguration(builder.Configuration, appSettings);

builder.Services.AddRepositories();

builder.Services.AddApplicationServices();

builder.Services.AddDatabaseLogging(builder.Configuration);

builder.Services.AddCloudFileStorage(appSettings);

builder.Services.AddGlobalExceptionHandling();

builder.Services.AddFluentValidation();

builder.Services.AddApplicationAuthentication(appSettings, "http://localhost:5173");

builder.Services.AddAuthorization();

builder.Services.AddCustomAuthorization();

builder.Services.AddApplicationCors();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.JsonSerializerOptions.WriteIndented = false;
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerDocumentation($"{appSettings.WebsiteName} API");

WebApplication app = builder.Build();

app.UseCors("FrontendClient");

app.UseApplicationMiddleware(appSettings);

app.Run();
