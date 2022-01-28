using System;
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
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string Name { get; set; }

        private DateTime? _startDateTime;

        public DateTime StartDialDate
        {
            get => _startDateTime ?? StartDate.GetValueOrDefault() + StartTime.GetValueOrDefault();
            set => _startDateTime = value;
        }

        public GreetingSound SoundFile { get; set; }
        public DateTime? StartDate { get; set; }

        public TimeSpan? StartTime { get; set; }

        //priority

        public int DialPlanId { get; set; }
        public CampaignType CampaignType { get; set; }

        public AgentSelectionType AgentSelectionType { get; set; }

        public string PostbackUrl { get; set; }

        public Queue Queue { get; set; }

        public long CallerId { get; set; }
        public CallerIdPool CallerIdPool { get; set; }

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
                AgentSelectionType = model.AgentSelectionType,
                PostbackUrl = model.PostbackUrl,
                SoundFile = model.SoundFile == null ? null : GreetingSound.FromSoundFile(model.SoundFile),
                Queue = model.Queue,
                StartDialDate = model.StartDialDate,
                StartDate = model.StartDialDate.Date,
                StartTime = model.StartDialDate.TimeOfDay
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
                        .WithMessage("{PropertyName} must not be empty when Agent Selection is Postback");
                });

            When(x => x.AgentSelectionType == AgentSelectionType.Queue,
                () =>
                {
                    RuleFor(x => x.QueueName)
                        .NotEmpty()
                        .WithMessage("Queue must not be empty when Agent Selection is Queue");
                });
        }
    }
}