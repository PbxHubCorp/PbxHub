using System;
using FluentValidation;
using PbxHub.Common.Campaigns.Enums;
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
        //soundfile

        public AgentSelectionType AgentSelectionType { get; set; }

        public string PostbackUrl { get; set; }

        //queue
        public long CallerId { get; set; }
        //callerIdPool

        public static AddEditCampaignCommand Create(int clientId) 
            => new() 
            {
                ClientId = clientId,
                SoundFile = new()
            };
        public static AddEditCampaignCommand FromModel(Campaign model)
            => new()
            {
                Id = model.Id,
                Name = model.Name,
                ClientId = model.ClientId,
                CallerId = model.CallerId,
                DialPlanId = model.DialPlanId,
                // CampaignType = context,
                // AgentSelectionType
                PostbackUrl = model.PostbackUrl,
                SoundFile = model.SoundFile == null ? null : GreetingSound.FromSoundFile(model.SoundFile),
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

            When(x => x.CampaignType == CampaignType.MachineDetectionLeaveAutomatedMessage, () =>
            {
                RuleFor(x => x.SoundFile.soundId)
                    .NotEmpty();
            });

            // When(x => x.AgentSelectionType == AgentSelectionType.Postback,
            //     () => { RuleFor(x => x.PostbackUrl).NotEmpty(); });
            //
            // When(x => x.AgentSelectionType == AgentSelectionType.Queue, 
            //     () => { RuleFor(x => x.Queue).NotEmpty(); });
        }
    }
}