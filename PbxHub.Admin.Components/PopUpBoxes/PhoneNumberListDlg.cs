using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class PhoneNumberListDlg
    {
        [Parameter]
        public List<PhoneNumber> PhoneNumbers { get; set; }

        [Parameter]
        public PhoneNumber SelectedNumber { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private List<PhoneNumber> FilteredNumbers { get; set; }
        private string SearchText { get; set; }
        private HashSet<PhoneNumber> SelectedNumbers { get; set; }

        protected override void OnParametersSet()
        {
            SelectedNumbers = new HashSet<PhoneNumber>();

            if (SelectedNumber != null)
            {
                SelectedNumbers.Add(SelectedNumber);
            }

            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredNumbers = PhoneNumbers.Where(number => number.phoneNumber1.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredNumbers = PhoneNumbers;
            }
            base.OnParametersSet();
        }

        private void OnSearchHandler()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredNumbers = PhoneNumbers.Where(number => number.phoneNumber1.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredNumbers = PhoneNumbers;
            }
        }

        private void OnSelectedItemsChanged(HashSet<PhoneNumber> selectedNumbers)
        {
            if (selectedNumbers.Count > 0)
            {
                SelectedNumber = selectedNumbers.Last();
                SelectedNumbers.Clear();
                SelectedNumbers.Add(SelectedNumber);
            }
            else
            {
                SelectedNumbers.Clear();
                SelectedNumber = null;
            }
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