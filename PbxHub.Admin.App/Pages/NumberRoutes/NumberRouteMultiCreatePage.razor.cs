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
        private bool _isValidForm;
        private List<DestinationType> _destinationTypes = new();
        private List<ToolTip> ToolTips { get; set; }

        private BulkCreateNumberRouteModel _model = new();
        private static DialogOptions DefaultDialogOptions =>  new() { MaxWidth = MaxWidth.Medium, FullWidth = true };
        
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

        protected override async Task OnInitializedAsync()
        {
            ToolTips = ToolTipService.GetToolTipsByCategory("NumberRoutes").ToList();

            await InitNumberRouteModel();
            _isLoading = false;
        }

        private void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/numberroutes");
        }
        
        private async Task InitNumberRouteModel()
        {
            try
            {
                _destinationTypes = (await ClientsService.GetDestinationTypes()).ToList();
            }
            catch (Exception e)
            {
                await NotificationService.OpenErrorAsync("Failed to initialize Number Route Form");
                Error.ProcessError(e);
            }
        }
        
        private Task OnDiscardNumberRoute()
        {
            //reset model
            _model = new BulkCreateNumberRouteModel();
            form.ResetValidation();
            return Task.CompletedTask;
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

        private async Task OnSave()
        {
            await form.Validate();
            if (!_isValidForm) return;
            
            try
            {
                // var numberRouteList = _model.PhoneNumbers
                //     .Select(number => new NumberRoute
                //     {
                //         phoneNumber = number,
                //         callerId = _model.CallerId,
                //         callerIdPool = _model.CallerIdPool,
                //         description = _model.Description,
                //         destination = _model.Destination,
                //         userFirst = _model.UserFirst
                //     }).ToList();
                
                await NumberRoutesService.CreateNumberRoutes(ClientId, _model);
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
            if (DestinationTypeNameIs(DestinationTypes.User))
            {
                await SelectUser();
            }
            else if (DestinationTypeNameIs(DestinationTypes.AutoAttendant))
            {
                await SelectAutoAttendant();
            }
            else if (DestinationTypeNameIs(DestinationTypes.CallFlow))
            {
                await SelectCallFlow();
            }
        }
        
        private async Task OnSelectFirstUser()
        {
            var userIds = new List<int> {_model.UserFirst.id};
      
            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["UserIds"] = userIds, ["IsMultiple"] = false };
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
                ["IsMultiple"] = true 
            };
            var dialog = DialogService.Show<SelectPhoneNumbersDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            var numbers = (List<PhoneNumber>)result.Data;
            if (numbers != null && numbers.Any())
            {
                _model.PhoneNumbers = numbers.Select(x => x.phoneNumber1).ToList();
            }
        }
        
        private Task OnTypeChanged(string value)
        {
            _model.DestinationTypeName = value;
            var type = _destinationTypes.Find(x => string.Equals(x.name, value, StringComparison.InvariantCultureIgnoreCase));
            _model.Destination.type = type;
            
            return Task.CompletedTask;
        }
        
        private async Task SelectAutoAttendant()
        {
            var autoAttendantId = 0;

            if (DestinationTypeNameIs(DestinationTypes.AutoAttendant))
            {
                autoAttendantId = _model.Destination.id;
            }

            var autoAttendantIds = new List<int> { autoAttendantId };

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["AutoAttendantIds"] = autoAttendantIds, ["IsMultiple"] = false };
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

            if (DestinationTypeNameIs(DestinationTypes.User))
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

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CallFlowIds"] = callFlowIds, ["IsMultiple"] = false };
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
        
        private bool DestinationTypeNameIs(DestinationTypes destinationType)
            => string.Equals(_model.DestinationTypeName.ToLower(), destinationType.ToString(),
                StringComparison.InvariantCultureIgnoreCase);
    }

    public class BulkCreateNumberRouteModel
    {
        public BulkCreateNumberRouteModel()
        {
            PhoneNumbers = new List<long>();
            Destination = new Destination();
            UserFirst = new UserLite();
            CallerIdPool = new CallerIdPool();
        }
        
        public List<long> PhoneNumbers { get; set; }
        public long? CallerId { get; set; }
        public Destination Destination { get; set; }
        public UserLite UserFirst { get; set; }
        public int? ClientId { get; set; }
        public string AssignDate { get; set; }
        public CallerIdPool CallerIdPool { get; set; }
        public string LastUsedInPoolDateTime { get; set; }
        public string Description { get; set; }
        
        public string UserFirstName
        {
            get
            {
                if (UserFirst == null) return "None";
                if (UserFirst.firstName == null && UserFirst.lastName == null)
                {
                    return "None";
                }
                return UserFirst.firstName + " " + UserFirst.lastName;
            }
            set
            {
                UserFirst ??= new UserLite();
                if (value == "None")
                {
                    UserFirst.id = 0;
                    UserFirst.firstName = null;
                    UserFirst.lastName = null;
                }
                else
                {
                    var names = value.Split(" ");
                    UserFirst.firstName = names.Length > 0 ? names[0] : null;
                    UserFirst.lastName = names.Length > 1 ? names[1] : null;
                }
            }
        }
        public string DestinationTypeName
        {
            get
            {
                if (Destination != null && Destination?.type != null)
                {
                    return Destination.type.name;
                }

                return string.Empty;
            }
            set
            {
                Destination ??= new Destination();
                Destination.type ??= new DestinationType();

                Destination.type.name = value;
            }
        }
        public string DestinationName
        {
            get => Destination != null ? Destination.name : string.Empty;
            set
            {
                Destination ??= new Destination();
                Destination.name = value;
            }
        }
        public string CallerIdPoolName
        {
            get => CallerIdPool != null ? CallerIdPool.poolName : string.Empty;
            set
            {
                CallerIdPool ??= new CallerIdPool();
                CallerIdPool.poolName = value;
            }
        }
    }
}