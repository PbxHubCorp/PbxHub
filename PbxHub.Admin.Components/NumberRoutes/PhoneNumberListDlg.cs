using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.NumberRoutes
{
    public partial class PhoneNumberListDlg
    {
        [Parameter]
        public List<PhoneNumber> QueueEligibleNumbers { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private List<PhoneNumber> FilteredNumbers { get; set; }
        private string SearchText { get; set; }
        private PhoneNumber SelectedNumber { get; set; }

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredNumbers = QueueEligibleNumbers.Where(number => number.phoneNumber1.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredNumbers = QueueEligibleNumbers;
            }
            base.OnParametersSet();
        }

        private void OnSearchHandler()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredNumbers = QueueEligibleNumbers.Where(number => number.phoneNumber1.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredNumbers = QueueEligibleNumbers;
            }
        }

        private async Task OnSelectedItemsChanged(HashSet<PhoneNumber> selectedNumbers)
        {
            SelectedNumber = selectedNumbers.Last();
        }

        private void OnAssignHandler()
        {
            MudDialog.Close(DialogResult.Ok<PhoneNumber>(SelectedNumber));
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}
