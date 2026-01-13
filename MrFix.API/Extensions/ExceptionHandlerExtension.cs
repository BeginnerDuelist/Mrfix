using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MrFix.Shared.Exceptions.Handlers;
using MrFix.Shared.Filters;

namespace MrFix.API.Extensions;

public static class ExceptionHandlerExtension
{
    public static IServiceCollection AddGlobalExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
            };
        });

        return services;
    }

    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<Program>();
        services.AddScoped<ValidationFilter>();

        return services;
    }
}
