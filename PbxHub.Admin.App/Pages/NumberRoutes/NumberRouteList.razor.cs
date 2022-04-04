using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.CallFlows;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Pages.NumberRoutes
{
    public partial class NumberRouteList
    {
        [CascadingParameter] public Error Error { get; set; }
        
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<NumberRoute> NumberRoutes { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<NumberRoute> OnEditNumberRoute { get; set; }

        [Parameter] public EventCallback<NumberRoute> OnDeleteNumberRoute { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        [Inject] private IDialogService DialogService { get; set; }
        [Inject] private INumberRoutesService NumberRoutesService { get; set; }
        [Inject] private INotificationService NotificationService { get; set; }

        private MudTable<NumberRoute> table;
        private string SearchText = null;
        private int _clientId;
        private HashSet<NumberRoute> _selectedNumberRoutes = new();
        private bool IsMultiSelect => _selectedNumberRoutes.Any() && _selectedNumberRoutes.Count > 1;
        protected override void OnInitialized()
        {
            _clientId = ClientId;
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (_clientId != ClientId)
            {
                _clientId = ClientId;
                _ = table.ReloadServerData();
            }
            base.OnParametersSet();
        }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

        private async Task OnEditHandler(NumberRoute numberRoute)
        {
            await OnEditNumberRoute.InvokeAsync(numberRoute);
        }

        private async Task OnDeleteHandler(NumberRoute numberRoute)
        {
            await OnDeleteNumberRoute.InvokeAsync(numberRoute);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<NumberRoute>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                }
            );

            switch (state.SortLabel)
            {
                case "phone_number":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.phoneNumber.ToString("+# (###) ###-####"))).ToList();
                    break;
                case "caller_id":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.callerId)).ToList();
                    break;
                case "user_first_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.userFirstName)).ToList();
                    break;
                case "destination_type_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.destinationTypeName)).ToList();
                    break;
                case "destination_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.destinationName)).ToList();
                    break;
                case "pool_name":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.callerIdPoolName)).ToList();
                    break;
            }

            return new TableData<NumberRoute> { TotalItems = TotalItems, Items = NumberRoutes };
        }

        private void ClearMultiSelect()
        {
            if (_selectedNumberRoutes.Select(x => x.numberRouteId).Any())
            {
                _selectedNumberRoutes.Clear();
            }
        }
        private async Task OnBulkAssignCallerIdPoolId()
        {
            // show selection dialog
            var dialogOptions = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true };
            var parameters = new DialogParameters
                { ["ClientId"] = ClientId, ["CallerIds"] = new List<int>(), ["IsMultiple"] = false };
            
            var dialog = DialogService.Show<SelectCallerIdPoolsDlg>(null, parameters, dialogOptions);
            
            var dialogResult = await dialog.Result;

            //NoOp
            if (dialogResult.Cancelled) return;

            var callerIdPool = (CallerIdPool)dialogResult.Data;

            if (callerIdPool == null) return;

            var selectedBulkCallerIdPoolId = callerIdPool.poolId;
            
            // confirm bulk assign
            if (_selectedNumberRoutes.Any(x => x.callerIdPool?.poolId != null))
            {
                var messageBoxResult = await DialogService.ShowMessageBox(
                    "Warning",
                    "One or more of the numbers you selected are already assigned to a CallerId Pool. Are you sure you want to continue?",
                    yesText: "Assign CallerId Pool", cancelText: "Cancel");
            
                if (messageBoxResult is null or false) return;
            }
            
            //send it!
            var numberRouteIds = _selectedNumberRoutes.Select(x => x.numberRouteId).ToList();
            try
            {

                var response =
                    await NumberRoutesService.BulkAssignCallerIdPoolAsync(ClientId, numberRouteIds,
                        selectedBulkCallerIdPoolId);

                if (!response.Succeeded)
                {
                    await NotificationService.OpenErrorAsync(response.Error);
                }
                else
                {
                    await NotificationService.OpenSuccessAsync(response.Message);
                }

                //trigger reload
                await table.ReloadServerData();
            }
            catch (Exception e)
            {
                await NotificationService.OpenErrorAsync("A server error occurred. Unable to assign CallerId Pool!");
                Error.ProcessError(e);
            }
        }


        private async Task OnBulkAssignCallFlow()
        {
            // show selection dialog
            var dialogOptions = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true };
            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentCallFlows"] = new List<int>(), ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallFlowsDlg>(null, parameters,dialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            var selectedCallFlow = (CallFlow)result.Data;
            
            if (selectedCallFlow == null) return;
            
            // confirm bulk assign
            if (_selectedNumberRoutes.Any(x => x.destination?.id != null))
            {
                var messageBoxResult = await DialogService.ShowMessageBox(
                    "Warning",
                    "One or more of the numbers you selected are already assigned to a destination. Are you sure you want to continue?",
                    yesText: $"Assign Call Flow", cancelText: "Cancel");
            
                if (messageBoxResult is null or false) return;
            }

            var numberRouteIds = _selectedNumberRoutes.Select(x => x.numberRouteId).ToList();
            try
            {
                var response = await NumberRoutesService.BulkAssignCallFlowAsync(ClientId, numberRouteIds, selectedCallFlow.id);
            
                if (!response.Succeeded)
                {
                    await NotificationService.OpenErrorAsync(response.Error);
                }
                else
                {
                    await NotificationService.OpenSuccessAsync(response.Message);
                }

                //trigger reload
                await table.ReloadServerData();
            }
            catch (Exception e)
            {
                await NotificationService.OpenErrorAsync("A server error occurred. Unable to assign Call Flow!");
                Error.ProcessError(e);
            }
        }
    }
}