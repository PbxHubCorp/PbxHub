using System;
using System.Security.Claims;
using PbxHub.Common.Auth;
using PbxHub.Shared.Extensions;

namespace PbxHub.Admin.App.Helpers;

public static class IdentityHelpers
{

    public static UserRole GetUserRole(ClaimsPrincipal userClaimsPrincipal)
    {
        var roles = EnumExtensions.GetEnumValues<UserRole>();
        foreach (var role in roles)
        {
            if (userClaimsPrincipal.IsInRole(role.ToString()))
            {
                return role;
            }
        }

        throw new ArgumentOutOfRangeException("Unable to match UserRole");
    }
}