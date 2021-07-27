using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.SharedModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PbxHubApi.Common.CallFlowModels
{
    public class CallFlow
    {
        public int id { get; set; }
        [StringLength(50)]
        public string Name { get; set; }
        public List<Step> Steps { get; set; } = new List<Step>();
        public List<Extension> Extensions { get; set; } = new List<Extension>();
        public int ClientId { get; set; }
        public PbxTimeZone TimeZone {get; set;}
    }

    public class Step
    {
        /// <summary>
        /// only used for ease of tracking user does not need this info
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Extension that the step is part of
        /// </summary>
        public Extension StepExtension { get; set; }
        public int StepNumber { get; set; }
        public CallFlowApplication Application { get; set; }
        public string ApplicationName { get; set; }
        public Destination Destination { get; set; }
        public OpenHours TimeCheckHours { get; set; }
        /// <summary>
        /// This is the extension that the call will go to if the time check evaluates to true.
        /// Should be null if this step is not a time check.
        /// </summary>
        public Extension TimeCheckExtension { get; set; }
        public string Description { get; set; }
    }

    public class Extension
    {
        public Extension()
        {

        }
        public Extension(string name)
        {
            Name = name;
        }
        public string Name { get; set; }
    }

    public enum CallFlowApplication
    {
        NoOp,
        TimeCheck,
        Destination
    }

}
