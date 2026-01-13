#region

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

#endregion

namespace MrFix.Shared.Authorization.CheckPermissionRequirement
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class CheckPermissionAttribute : AuthorizeAttribute
    {
        public const string CheckPermissionPolicyName = "CheckPermission";
        public List<string> Permissions { get; }
        public bool AllPermissions { get; set; }

        public CheckPermissionAttribute(string permission) : base(
            CheckPermissionPolicyName)
        {
            AllPermissions = true;
            Permissions = new List<string>()
            {
                permission
            };
        }

        public CheckPermissionAttribute(bool allPermissions = true,
            params string[] permissions) : base(
            CheckPermissionPolicyName)
        {
            AllPermissions = allPermissions;
            Permissions = permissions.ToList();
        }

        public CheckPermissionAttribute(string permission, bool allPermissions = true) : base(
            CheckPermissionPolicyName)
        {
            AllPermissions = allPermissions;
            Permissions = new List<string>()
            {
                permission
            };
        }
    }
}


