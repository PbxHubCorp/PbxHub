using PbxHub.Common.Auth;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Helpers;

public static class FeaturePermissions
{
    public static bool CanAccessDialer(UserRole userRole, Client client)
    {
        return userRole != UserRole.CustomerAdmin || client.dialer;
    }
}