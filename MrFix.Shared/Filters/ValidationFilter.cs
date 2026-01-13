using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MrFix.Shared.Filters;

public class ValidationFilter : IAsyncActionFilter
{
    private readonly IServiceProvider _serviceProvider;

    public ValidationFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (KeyValuePair<string, object?> argument in context.ActionArguments)
        {
            if (argument.Value is null)
            {
                continue;
            }

            Type argumentType = argument.Value.GetType();
            Type validatorType = typeof(IValidator<>).MakeGenericType(argumentType);
            
            if (_serviceProvider.GetService(validatorType) is IValidator validator)
            {
                ValidationContext<object> validationContext = new ValidationContext<object>(argument.Value);
                ValidationResult validationResult = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);
                
                if (!validationResult.IsValid)
                {
                    throw new ValidationException(validationResult.Errors);
                }
            }
        }

        await next();
    }
}

