using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PhoneNumbers
{
    public partial class PhoneNumberList
    {
        [Parameter]
        public IEnumerable<PhoneNumber> PhoneNumbers { get; set; } = new List<PhoneNumber>();
    }
}
