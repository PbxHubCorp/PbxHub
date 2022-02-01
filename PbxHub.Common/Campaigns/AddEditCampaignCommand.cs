using System;
using System.Text.RegularExpressions;
using FluentValidation;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Campaigns.Enums;
using PbxHub.Common.Queues;
using PbxHub.Common.Shared.Validation;
using PbxHub.Common.Sounds;

namespace PbxHub.Common.Campaigns
{
    public class AddEditCampaignCommand
    {
        public AgentSelectionType AgentSelectionType { get; set; }

        public int Id { get; set; }

        public long CallerId { get; set; }

        public CallerIdPool CallerIdPool { get; set; }

        public CampaignType CampaignType { get; set; }

        public int ClientId { get; set; }

        public int DialPlanId { get; set; }
        public bool IsArchived { get; set; }

        public string Name { get; set; }

        public string PostbackUrl { get; set; }

        //priority

        public Queue Queue { get; set; }

        public byte RingTime { get; set; }

        public GreetingSound SoundFile { get; set; }

        public DateTime? StartDialDate => (StartDate?.Date + StartTime)?.ToUniversalTime();

        public DateTime? StartDate { get; set; }
        public TimeSpan? StartTime { get; set; }

        public bool WrapEnabled { get; set; }

        public short WrapLength { get; set; }

        public string SoundFileName => SoundFile?.soundFile ?? string.Empty;
        public string CallerIdPoolName => CallerIdPool?.poolName ?? string.Empty;
        public string QueueName => Queue?.queueName;

        public static AddEditCampaignCommand Create(int clientId)
            => new()
            {
                ClientId = clientId,
            };

        public static AddEditCampaignCommand FromModel(Campaign model)
            => new()
            {
                Id = model.Id,
                Name = model.Name,
                ClientId = model.ClientId,
                CallerId = model.CallerId,
                CallerIdPool = model.CallerIdPool,
                DialPlanId = model.DialPlanId,
                CampaignType = model.CampaignType,
                IsArchived = model.Archived,
                AgentSelectionType = model.AgentSelectionType,
                PostbackUrl = model.PostbackUrl,
                SoundFile = model.SoundFile == null ? null : GreetingSound.FromSoundFile(model.SoundFile),
                Queue = model.Queue,
                RingTime = model.RingTime,
                StartDate = model.StartDialDate.ToLocalTime().Date,
                StartTime = model.StartDialDate.ToLocalTime().TimeOfDay,
                WrapEnabled = model.WrapEnabled,
                WrapLength = model.WrapLength
            };
    }

    public class AddEditCampaignValidator : BaseValidator<AddEditCampaignCommand>
    {
        public AddEditCampaignValidator()
        {
            RuleFor(x => x.ClientId)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(3, 150);

            // RuleFor(x => x.StartDateTime)
            //     .GreaterThan(_ => DateTime.Now);

            // Currently bug with FluentValidation on MudBlazor DatePicker. It calls validation before initialization of property causing null ref
            // https://github.com/MudBlazor/MudBlazor/issues/3616

            // RuleFor(x => x.StartDate)
            //     .NotEmpty()
            //     .GreaterThanOrEqualTo(_ => DateTime.Today);
            //
            // When(x => x.StartDate.HasValue && x.StartDate.Value.Date.Equals(DateTime.Today),
            //     () =>
            //     {
            //         RuleFor(x => x.StartTime)
            //             .NotEmpty()
            //             .GreaterThan(_ => DateTime.Now.TimeOfDay);
            //     });

            RuleFor(x => x.CampaignType)
                .NotEmpty()
                .NotEqual(CampaignType.None);

            RuleFor(x => x.AgentSelectionType)
                .NotEmpty()
                .NotEqual(AgentSelectionType.None);

            RuleFor(x => x.CallerId)
                .NotEmpty();

            When(x => x.CallerId > 0,
                () =>
                {
                    RuleFor(x => x.CallerId)
                        .Must(x => Regex.IsMatch(x.ToString(), @"^(1)?\d{3}\d{3}\d{4}$"))
                        .WithMessage("Please provide a valid phone number starting with '1'");
                });

            When(
                x => x.CampaignType == CampaignType.MachineDetectionLeaveAutomatedMessage &&
                     x.AgentSelectionType == AgentSelectionType.Queue,
                () =>
                {
                    RuleFor(x => x.SoundFileName)
                        .NotEmpty()
                        .WithMessage(
                            "Sound File can not be empty when Campaign Type:'Machine Detection Leave Automated Message' and 'Queue' is selected");
                });

            When(x => x.AgentSelectionType == AgentSelectionType.Postback,
                () =>
                {
                    RuleFor(x => x.PostbackUrl)
                        .NotEmpty()
                        .WithMessage("{PropertyName} can not be empty when Agent Selection is Postback");
                });

            When(x => x.AgentSelectionType == AgentSelectionType.Queue,
                () =>
                {
                    RuleFor(x => x.QueueName)
                        .NotEmpty()
                        .WithMessage("Queue can not be empty when Agent Selection is Queue");
                });

            RuleFor(x => x.RingTime)
                .GreaterThanOrEqualTo(_ => 15);

            When(x => x.WrapEnabled,
                () =>
                {
                    RuleFor(x => x.WrapLength)
                        .NotNull()
                        .Must(x => x is 0 or >= 5)
                        .WithMessage("Value must be 0 for indefinite, or at least 5.");
                });
        }
    }
}