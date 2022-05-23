using System;
namespace PbxHubApi.Common.PbxControlModels
{
    public class OutboundDialPlanInformation
    {
        /// <summary>
        /// Client License Key.
        /// </summary>
        public Guid ClientKey { get; set; }

        /// <summary>
        /// The dialplan to notify with.
        /// </summary>
        public Guid DialPlanID { get; set; }

        /// <summary>
        /// Outbound Caller Id number to be used.
        /// </summary>
        public string CallerID { get; set; }

        /// <summary>
        /// Number of attempts allowed.  Defaults to 1.
        /// </summary>
        public int Attempts { get; set; }

        /// <summary>
        /// Determines the pause in seconds before another attempt is made.  This is only useful when Attempts is > 1.
        /// </summary>
        public short NextAttemptInSeconds { get; set; }

        /// <summary>
        /// Allows setting a lookup id
        /// </summary>
        public string ReferenceID { get; set; }

        /// <summary>
        /// Dial plan vars set at the beginning of a call.
        /// </summary>
        public Variable[] DialPlanVariables { get; set; }
    }

    public class Variable
    {
        public string VariableName { get; set; }

        public string VariableValue { get; set; }
    }
}
