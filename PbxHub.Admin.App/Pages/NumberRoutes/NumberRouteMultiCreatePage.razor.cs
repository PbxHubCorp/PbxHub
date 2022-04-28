using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.CallFlows;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Shared;
using PbxHub.Common.Shared.Validation;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Pages.NumberRoutes
{
    public partial class NumberRouteMultiCreatePage
    {
        [CascadingParameter] public Error Error { get; set; }

        [Parameter] public int ClientId { get; set; }

        [Inject] INotificationService NotificationService { get; set; }
        [Inject] IClientsService ClientsService { get; set; }
        
        [Inject] INumberRoutesService NumberRoutesService { get; set; }
        [Inject] IToolTipService ToolTipService { get; set; }
        
        [Inject] IDialogService DialogService { get; set; }
        
        [Inject] NavigationManager Nav { get; set; }

        private bool _isLoading = true;
        private MudForm form { get; set; }
        private List<DestinationType> _destinationTypes = new();
        private List<ToolTip> ToolTips { get; set; }

        private BulkCreateNumberRouteModel _model = new();
        private BulkCreateRouteNumberRouteValidator _modelValidator = new();
        private static DialogOptions DefaultDialogOptions =>  new() { MaxWidth = MaxWidth.Medium, FullWidth = true };
        private FluentValueValidator<long?> _callerIdValidator = new(value => value.PhoneNumber());
        
        /// <summary>
        /// safe display of phone numbers for text box
        /// </summary>
        private string PhoneNumbersDisplay
        {
            get
            {
                var phoneNumberCount = _model.PhoneNumbers?.Count;
                return phoneNumberCount is null or 0 
                    ? string.Empty 
                    : $"{phoneNumberCount} number{(phoneNumberCount > 1 ? "s" : string.Empty)} selected";
            }
        }

        private bool IsCallerIdRouting => _model.RouteType == NumberRouteType.CallerId;
        private bool IsDisabledPhoneNumberSelect()
        {
            var callerIdValidation = _callerIdValidator.Validate(_model.CallerId); // double validation but only workaround for reactive form validation
            return _model.RouteType == NumberRouteType.NotSelected || (IsCallerIdRouting && !callerIdValidation.IsValid);
        }


        protected override void OnInitialized()
        {
            ToolTips = ToolTipService.GetToolTipsByCategory("NumberRoutes").ToList();
            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InitNumberRouteModel();
                _isLoading = false;
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        private void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/numberroutes");
        }
        
        private async Task InitNumberRouteModel()
        {
            try
            {
                _destinationTypes = (await ClientsService.GetDestinationTypesAsync()).Data
                    .Where(t => !t.name.Equals("Unassigned", StringComparison.InvariantCultureIgnoreCase))
                    .ToList();
            }
            catch (Exception e)
            {
                await NotificationService.OpenErrorAsync("Failed to initialize Number Route Form");
                Error.ProcessError(e);
            }
        }
        
        private Task OnDiscardNumberRoute()
        {
            _model = new BulkCreateNumberRouteModel();
            form.Reset();
            return Task.CompletedTask;
        }
        
        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            return tooltip == null ? string.Empty : tooltip.description;
        }

        private async Task OnSave()
        {
            await form.Validate();
            if (!form.IsValid) return;
            
            try
            {
                _model.ClientId = ClientId;
                var response = await NumberRoutesService.CreateNumberRoutes(ClientId, _model);
                if (!response.Succeeded)
                {
                    await NotificationService.OpenErrorAsync(response.Error);
                    return;
                }
                
                await NotificationService.OpenSuccessAsync(response.Message);
                GotoList();
            }
            catch (Exception e)
            {
                await NotificationService.OpenErrorAsync("An error occured on the server. Failed to save number routes!");
                Error.ProcessError(e);
            }
        }

        private async Task OnSelectCallerIdPool()
        {
            var callerIdPoolIds = new List<int>();

            if (_model.CallerIdPool != null && _model.CallerIdPool.poolId != 0)
            {
                callerIdPoolIds.Add(_model.CallerIdPool.poolId);
            }

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CallerIds"] = callerIdPoolIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallerIdPoolsDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            _model.CallerIdPool = (CallerIdPool)result.Data;
        }

        private async Task OnSelectDestination()
        {
            if (ModelDestinationTypeNameIs("User"))
            {
                await SelectUser();
            }
            else if (ModelDestinationTypeNameIs("AutoAttendant"))
            {
                await SelectAutoAttendant();
            }
            else if (ModelDestinationTypeNameIs("CallFlow"))
            {
                await SelectCallFlow();
            }
        }
        
        private async Task OnSelectFirstUser()
        {
            var userIds = new List<int> {_model.UserFirst.id};
      
            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentUsers"] = userIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectFirstUsersDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            var userLite = (UserLite)result.Data;
            if (userLite == null)
            {
                _model.UserFirst = new UserLite();
            }
            else
            {
                _model.UserFirstName = userLite.fullName;
                _model.UserFirst = userLite;
            }
        }

        private async Task OnSelectNumber()
        {
            var parameters = new DialogParameters { 
                ["ClientId"] = ClientId, 
                ["CurrentNumbers"] = _model.PhoneNumbers ?? new List<long>(),
                ["IsMultiple"] = true,
                ["CallerId"] = _model.CallerId
            };
            var dialog = DialogService.Show<SelectNumberRoutePhoneNumberDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled || result.Data == null) return;

            var numbers = (List<PhoneNumber>)result.Data;
            if (numbers != null)
            {
                _model.PhoneNumbers = numbers.Select(x => x.phoneNumber1).ToList();
            }
        }
        
        private Task OnDestinationTypeChanged(string value)
        {
            var type = _destinationTypes.Find(x => string.Equals(x.name, value, StringComparison.InvariantCultureIgnoreCase));
            _model.Destination.type = type;
            return Task.CompletedTask;
        }
        
        private async Task SelectAutoAttendant()
        {
            var autoAttendantId = 0;

            if (ModelDestinationTypeNameIs("AutoAttendant"))
            {
                autoAttendantId = _model.Destination.id;
            }

            var autoAttendantIds = new List<int> { autoAttendantId };

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentAttendants"] = autoAttendantIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectAutoAttendantsDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            var attendant = (AutoAttendant)result.Data;

            if (attendant != null)
            {
                _model.DestinationName = attendant.planName;
                _model.Destination.id = attendant.id;
                _model.Destination.name = attendant.planName;    
            }
        }

        private async Task SelectUser()
        {
            var userId = 0;

            if (ModelDestinationTypeNameIs("User"))
            {
                userId = _model.Destination.id;
            }

            var userIds = new List<int>();
            userIds.Add(userId);

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["UserIds"] = userIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectUsersDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;
            
            var user = (User)result.Data;

            if (user != null)
            {
                _model.DestinationName = user.fullName;
                _model.Destination.id = user.userId;
                _model.Destination.name = user.fullName;    
            }
        }
        
        private async Task SelectCallFlow()
        {
            int callFlowId = 0;

            if (_model.Destination != null)
            {
                callFlowId = _model.Destination.id;
            }

            List<int> callFlowIds = new List<int>();
            callFlowIds.Add(callFlowId);

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentCallFlows"] = callFlowIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallFlowsDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            var callFlow = (CallFlow)result.Data;

            if (callFlow != null)
            {
                _model.DestinationName = callFlow.name;
                _model.Destination.id = callFlow.id;
                _model.Destination.name = callFlow.name;
            }
        }
        
        private bool ModelDestinationTypeNameIs(string destinationTypeName)
            => string.Equals(_model.DestinationTypeName.ToLower(), destinationTypeName,
                StringComparison.InvariantCultureIgnoreCase);
        
        private Task OnRouteTypeChange(NumberRouteType type)
        {
            _model.RouteType = type;
            if (type == NumberRouteType.Default && _model.CallerId.HasValue)
            {
                _model.CallerId = null;
            }
            return Task.CompletedTask;
        }
    }
}