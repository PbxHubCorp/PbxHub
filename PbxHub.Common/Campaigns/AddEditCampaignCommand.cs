using System;
using FluentValidation;
using PbxHub.Common.Campaigns.Enums;
using PbxHub.Common.Shared.Validation;

namespace PbxHub.Common.Campaigns
{
    public class AddEditCampaignCommand
    {
        public string Name { get; set; }
        public DateTime StartDateTime { get; set; }
        //priority
        
        public CampaignType CampaignType { get; set; }
        //soundfile
        
        public AgentSelectionType AgentSelectionType { get; set; }
        public string PostbackUrl { get; set; }
        //queue
        public string CallerId { get; set; }
        //callerIdPool
        
    }

    public class AddEditCampaignValidator : BaseValidator<AddEditCampaignCommand>
    {
        public AddEditCampaignValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(3, 200);

            RuleFor(x => x.CampaignType)
                .NotEmpty()
                .IsInEnum()
                .NotEqual(CampaignType.None);
            
            RuleFor(x => x.AgentSelectionType)
                .NotEmpty()
                .IsInEnum();

            RuleFor(x => x.CallerId)
                .NotEmpty();
        }
    }
}