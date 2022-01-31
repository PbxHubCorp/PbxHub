using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using MudBlazor;
using PbxHub.Admin.App.Store.CallerIdPools;
using PbxHub.Admin.App.Store.CallerIdPools.Actions;
using PbxHub.Common.CallerIdPools;

namespace PbxHub.Admin.App.Dialogs.Shared
{
    public class SelectCallerIdPoolsBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<CallerIdPoolsState> State { get; set; } = null!;
        [Parameter] public int ClientId { get; set; }
        [Parameter] public List<int> CallerIds { get; set; }
        [Parameter] public bool IsMultiple { get; set; }
        [CascadingParameter] public MudDialogInstance MudDialog { get; set; }

        public HashSet<CallerIdPool> SelectedCallerIds { get; set; }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                State.StateChanged += OnStateChanged;
                InitDialog();
            }

            return base.OnAfterRenderAsync(firstRender);
        }

        protected override void Dispose(bool disposing)
        {
            State.StateChanged -= OnStateChanged;
            base.Dispose(disposing);
        }

        private void OnStateChanged(object? sender, CallerIdPoolsState state)
            => InvokeAsync(StateHasChanged);

        private void InitDialog()
        {
            Dispatcher.Dispatch(new CallerIdPoolGetListAction(ClientId));
        }

        public void OnAssignHandler()
        {
            if (IsMultiple == true)
            {
                MudDialog.Close(DialogResult.Ok<List<CallerIdPool>>(SelectedCallerIds.ToList()));
            }
            else
            {
                MudDialog.Close(DialogResult.Ok<CallerIdPool>(SelectedCallerIds.First()));
            }
        }

        public void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        public void SelectCallerIdPools(HashSet<CallerIdPool> callerIdPools)
        {
            SelectedCallerIds = callerIdPools;
        }
    }
}
