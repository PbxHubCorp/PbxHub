using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using PbxHub.Admin.Components.PopUpBoxes;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantList
    {
        [Parameter]
        public IEnumerable<AutoAttendant> Attendants { get; set; } = new List<AutoAttendant>();

        [Parameter]
        public EventCallback<int> OnDeleteAttendant { get; set; }

        protected int AttendantId { get; set; }

        protected ConfirmMessageBox DeleteConfirmation { get; set; }

        protected void OnDeleteHandler(int attendantId)
        {
            AttendantId = attendantId;
            DeleteConfirmation.Show();
        }

        protected async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteAttendant.InvokeAsync(AttendantId);
            }
        }
    }
}
