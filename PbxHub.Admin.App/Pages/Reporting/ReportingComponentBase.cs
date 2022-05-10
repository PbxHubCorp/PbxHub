using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Pages.Reporting;

public class ReportingComponentBase : ComponentBase
{
    [CascadingParameter] protected Error Error { get; set; }

    [CascadingParameter]
    protected Task<AuthenticationState> AuthenticationStateTask { get; set; }

    [Inject] private IClientsService ClientsService { get; set; }

    protected Client Client = new();
    protected bool IsFeatureEnabled;

    protected async Task AuthorizeFeature(int clientId)
    {
        await GetClientInfoAsync(clientId);
        var user = (await AuthenticationStateTask).User;
        IsFeatureEnabled = FeaturePermissions.CanAccessReporting(IdentityHelpers.GetUserRole(user), Client);
    }

    protected async Task GetClientInfoAsync(int clientId)
    {
        try
        {
            Client = (await ClientsService.GetClientAsync(clientId)).Data;
        }
        catch (Exception e)
        {
            Error.ProcessError(e);
        }
    }
}