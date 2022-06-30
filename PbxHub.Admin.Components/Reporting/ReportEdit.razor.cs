using System;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.Reporting;
using PbxHub.Common.ToolTip;
using PbxHub.Shared.Validation;
using FluentValidation;

namespace PbxHub.Admin.Components.Reporting
{
    public partial class ReportEdit
    {
        [Parameter] public Report ReportModel { get; set; }

        [Parameter] public List<int> EmailRecipientUserIds { get; set; }

        [Parameter] public EventCallback OnSelectFilter { get; set; }

        [Parameter] public EventCallback<Report> OnSaveReport { get; set; }

        [Parameter] public EventCallback OnDiscardReport { get; set; }

        [Parameter] public EventCallback OnSelectEmailRecipients { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private TimeSpan? _reportTime;
        
        private FluentValueValidator<int> _emailRecipientsValidator = new(value => value
            .NotEmpty()
            .WithMessage("Notification Recipient(s) required."));

        protected override void OnParametersSet()
        {
            _reportTime = ReportModel.time.ToLocalTime().TimeOfDay;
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

        private async Task OnSelectFilterHandler()
        {
            await OnSelectFilter.InvokeAsync();
        }

        private async Task OnSubmitHandler()
        {
            BuildTimeFromPickers();
            await form.Validate();
            if (ValidSuccess)
            {
                await OnSaveReport.InvokeAsync(ReportModel);
            }
        }

        public async Task OnDiscardHandler()
        {
            await OnDiscardReport.InvokeAsync();
        }

        private async Task OnSelectEmailRecipientsHandler()
            => await OnSelectEmailRecipients.InvokeAsync();

        private void BuildTimeFromPickers()
        {
            var dateWithTime = ReportModel.time.ToLocalTime().Date.Add(_reportTime ?? TimeSpan.Zero);
            ReportModel.time = dateWithTime.ToUniversalTime();
        }
    }
}
