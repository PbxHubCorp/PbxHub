using System;
using System.Collections.Generic;
using FluentValidation;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;

namespace PbxHubApi.Common.NumberRouteModels
{
    public class BulkCreateNumberRoute
    {
        public BulkCreateNumberRoute()
        {
            UserFirst = new UserLite();
            Destination = new Destination();
        }

        public int NumberRouteId { get; set; }
        public NumberRouteType RouteType { get; set; }
        public List<long> PhoneNumbers { get; set; }
        public long? CallerId { get; set; }
        public Destination Destination { get; set; }
        public UserLite UserFirst { get; set; }
        public int? ClientId { get; set; }
        public DateTime? AssignDate { get; set; }
        public CallerIdPool CallerIdPool { get; set; }
        public DateTime? LastUsedInPoolDateTime { get; set; }
        public string Description { get; set; }
    }

    public class BulkCreateNumberRouteValidator : AbstractValidator<BulkCreateNumberRoute>
    {
        public BulkCreateNumberRouteValidator()
        {
            RuleFor(x => x.ClientId)
                .NotEmpty();

            RuleFor(x => x.PhoneNumbers)
                .NotEmpty();

            RuleFor(x => x.RouteType)
                .IsInEnum()
                .Must(x => x != NumberRouteType.NotSelected)
                .WithMessage("'Route Type' must not be default");

            When(x => x.RouteType == NumberRouteType.CallerId,
                () =>
                {
                    RuleFor(x => x.CallerId)
                        .Cascade(CascadeMode.Stop)
                        .Must(x => x != null).WithMessage("'CallerId' must not be null")
                        .Must(x => x != null && x.Value != 0).WithMessage("'CallerId' must not be default");
                });

            RuleFor(x => x.Destination)
                .Cascade(CascadeMode.Stop)
                .Must(x => x != null).WithMessage("'Destination' must not be null")
                .Must(x => x.id != 0).WithMessage("'Destination' must not be default")
                .DependentRules(() =>
                {
                    RuleFor(x => x.Destination.Type)
                        .Cascade(CascadeMode.Stop)
                        .Must(x => x != null).WithMessage("'Destination Type' must not be null")
                        .Must(x => x.id != 0).WithMessage("'Destination Type' must not be default");
                });
        }
    }
}