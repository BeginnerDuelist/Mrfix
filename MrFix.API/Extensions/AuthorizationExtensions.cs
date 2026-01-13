#region

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using MrFix.Shared.Authorization.CheckPermissionRequirement;

#endregion

namespace MrFix.API.Extensions;

public static class AuthorizationExtensions
{
    public static void AddCustomAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
                options.AddPolicy(CheckPermissionAttribute.CheckPermissionPolicyName,
                policyBuilder => { policyBuilder.Requirements.Add(new CheckPermissionRequirement()); });
        });

        services.AddScoped<IAuthorizationHandler, Authorization.CheckPermissionRequirementHandler>();
    }
}
