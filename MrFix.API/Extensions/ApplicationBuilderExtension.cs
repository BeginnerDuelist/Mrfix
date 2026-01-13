using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using MrFix.Shared.Middleware;
using MrFix.Shared.Settings;

namespace MrFix.API.Extensions;

public static class ApplicationBuilderExtension
{
    public static WebApplication UseApplicationMiddleware(this WebApplication app, AppSettings appSettings)
    {
        app.UseMiddleware<RequestResponseLoggingMiddleware>();

        app.UseExceptionHandler();
        
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerDocumentation($"{appSettings.WebsiteName} API");
        }
        app.UseCors("FrontendClient");

        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.UseSession();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        return app;
    }
}
