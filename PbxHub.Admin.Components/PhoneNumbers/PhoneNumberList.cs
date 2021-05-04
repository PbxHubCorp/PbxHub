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

        private static Dictionary<string, string> HEADER_TABLE_PHONENUMBER = new Dictionary<string, string>()
        {
            { "phoneNumber", "Phone Number" }
        };

        protected void OnDeleteHandler(int numberId)
        {
            OnDeletePhoneNumber.InvokeAsync(numberId);
        }
    }
}
