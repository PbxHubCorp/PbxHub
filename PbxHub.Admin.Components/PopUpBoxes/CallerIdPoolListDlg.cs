using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class CallerIdPoolListDlg
    {
        [Parameter]
        public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter]
        public CallerIdPool SelectedCallerIdPool { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private List<CallerIdPool> FilteredCallerIdPools { get; set; }
        private string SearchText { get; set; }
        private HashSet<CallerIdPool> SelectedCallerIdPools { get; set; }

        protected override void OnParametersSet()
        {
            SelectedCallerIdPools = new HashSet<CallerIdPool>();

            if (SelectedCallerIdPool != null)
            {
                SelectedCallerIdPools.Add(SelectedCallerIdPool);
            }

            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredCallerIdPools = CallerIdPools.Where(callerIdPool => callerIdPool.poolName.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredCallerIdPools = CallerIdPools;
            }
            base.OnParametersSet();
        }

        private void OnSearchHandler()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredCallerIdPools = CallerIdPools.Where(callerIdPool => callerIdPool.poolName.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredCallerIdPools = CallerIdPools;
            }
        }

        private void OnSelectedItemsChanged(HashSet<CallerIdPool> selectedCallerIdPools)
        {
            if (selectedCallerIdPools.Count > 0)
            {
                SelectedCallerIdPool = selectedCallerIdPools.Last();
                SelectedCallerIdPools.Clear();
                SelectedCallerIdPools.Add(SelectedCallerIdPool);
            }
            else
            {
                SelectedCallerIdPools.Clear();
                SelectedCallerIdPool = null;
            }
        }

        private void OnAssignHandler()
        {
            MudDialog.Close(DialogResult.Ok<CallerIdPool>(SelectedCallerIdPool));
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}
