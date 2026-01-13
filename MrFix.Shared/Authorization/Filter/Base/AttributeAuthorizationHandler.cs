#region

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

#endregion

namespace MrFix.Shared.Authorization.Filter.Base
{
    public abstract class AttributeAuthorizationHandler<TRequirement, TAttribute>
        : AuthorizationHandler<TRequirement>
        where TRequirement : IAuthorizationRequirement
        where TAttribute : Attribute
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, TRequirement requirement)
        {
            TAttribute attribute = null;
            if (context.Resource is DefaultHttpContext httpContext)
            {
                Endpoint endpoint = httpContext.GetEndpoint();

                if (endpoint != null)
                {
                    attribute = endpoint.Metadata.GetMetadata<TAttribute>();
                }
            }

            return HandleRequirementAsync(context, requirement, attribute);
        }

        protected abstract Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            TRequirement requirement,
            TAttribute attribute);
    }
}








