using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PhoneNumbers
{
    public partial class PhoneNumberList
    {
        [Parameter]
        public List<PhoneNumber> PhoneNumbers { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public EventCallback<int> OnDeletePhoneNumber { get; set; }

        protected void OnDeleteHandler(int numberId)
        {
            OnDeletePhoneNumber.InvokeAsync(numberId);
        }
    }
}
