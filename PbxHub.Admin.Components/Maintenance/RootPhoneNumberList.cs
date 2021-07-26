using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class RootPhoneNumberList
    {
        [Parameter]
        public List<RootPhoneNumber> RootPhoneNumbers { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteRootPhoneNumber { get; set; }

        [Parameter]
        public EventCallback<PhoneNumber> OnAddRootPhoneNumber { get; set; }

        private List<RootPhoneNumber> FilteredNumbers { get; set; }
        private MudMessageBox MBox { get; set; }
        private RootPhoneNumber SelectedNumber { get; set; }

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredNumbers = RootPhoneNumbers.Where(number => number.phoneNumber.phoneNumber1.ToString().ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredNumbers = RootPhoneNumbers;
            }
            base.OnParametersSet();
        }

        private async Task DeleteNumberRoute(RootPhoneNumber rootPhoneNumber)
        {
            SelectedNumber = rootPhoneNumber;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteRootPhoneNumber.InvokeAsync(rootPhoneNumber.phoneNumber.id);
            }
        }
    }
}