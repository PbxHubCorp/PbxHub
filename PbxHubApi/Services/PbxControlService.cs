using Microsoft.EntityFrameworkCore;
using pbxc;
using PbxHubApi.Database.Contexts.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ServiceModel;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PbxHubApi.Common.PbxControlModels;
using PbxHubApi.Database.PbxModels;
using System.Net;
using PbxHubApi.Helpers;
using PbxHub.Shared.Wrappers;

namespace PbxHubApi.Services
{
    public interface IPbxControlService
    {
        Task<IPAddress> GetPbxIpByChannelKey(Guid channelKey);
        Task<IPAddress> GetPbxIpByUserKey(Guid userKey);
        Task<List<string>> GetPeers(string machineName);
        Task<List<long>> InsertOutboundDialPlanPhoneNumbers(InsertOutboundDialPlanPhoneNumbers iodppn);
        Task<Response> StartOutboundDialPlan(OutboundDialPlanInformation planInformation, IPAddress remoteIp);
        Task<bool> StartDialPlanOnChannel(Guid channelKey, Guid DialPlanID, Dictionary<string, string> sessionVariables);
    }

    public class PbxControlService : IPbxControlService
    {
        private readonly SCdynePBXContext _context;
        public IConfiguration Configuration { get; }

        public PbxControlService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<IPAddress> GetPbxIpByChannelKey(Guid channelKey) => await UtilityHelper.FindPBXByChannelKey(_context, channelKey);
        
        public async Task<IPAddress> GetPbxIpByUserKey(Guid UserKey) => await Helpers.UtilityHelper.FindPBXByUser(_context, UserKey);

        public async Task<List<string>> GetPeers(string machineName)
        {
            using (PBXControlWCFClient pc = new(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                new EndpointAddress(new Uri($"net.tcp://{machineName}:8523/PBXControl"), new System.ServiceModel.DnsEndpointIdentity("localhost"))))
            {
                var peers = await pc.GetPeersAsync();
                return peers.ToList();
            }
        }

        public async Task<List<long>> InsertOutboundDialPlanPhoneNumbers(InsertOutboundDialPlanPhoneNumbers iodppn)
        {
            await Task.CompletedTask;
            List<long> ret = new List<long>();

            var ServerTime = _context.SqlTimes.FromSqlRaw("SELECT GETUTCDATE() as ServerTime").First();
            var SqlTime = ServerTime.ServerTime;

            if (iodppn.StartTime < SqlTime)
            {
                iodppn.StartTime = (DateTime)SqlTime;
            }

            // Get Information For Dialing

            if (iodppn.CallsPerMinute <= 0)
            {
                iodppn.CallsPerMinute = 6;
            }

            if (iodppn.CallsPerMinute >= 100)
            {
                iodppn.CallsPerMinute = 100;
            }

            byte Attempts = 1;
            int MillisecondsBetweenCalls = 60000 / iodppn.CallsPerMinute;

            var client = _context.Clients
                .AsNoTracking()
                .Where(x => x.LicenseKey == iodppn.ClientID)
                .FirstOrDefaultAsync();

            if (client == null)
            {
                return ret;
            }

            var outboundDialPlan = await _context.OutboundDialPlans
                .AsNoTracking().
                Where(x => x.OutboundDialPlanId == iodppn.OutboundDialPlanID && x.ClientId == client.Id)
                .FirstOrDefaultAsync();

            if (outboundDialPlan == null)
            {
                return ret;
            }

            DataTable dtPhoneNumbers = new DataTable();
            dtPhoneNumbers.Columns.Add(new DataColumn("OutboundDialPlanID", typeof(int)));
            dtPhoneNumbers.Columns.Add(new DataColumn("PhoneNumber", typeof(long)));
            dtPhoneNumbers.Columns.Add(new DataColumn("AttemptsRemaining", typeof(byte)));
            dtPhoneNumbers.Columns.Add(new DataColumn("NextDialAttempt", typeof(DateTime)));
            dtPhoneNumbers.Columns.Add(new DataColumn("MiscInfo", typeof(string)));

            string tempMiscInfo = "";
            for (int i = 0; i < iodppn.PhoneNumbers.Length; i++)
            {
                long tP = 0;

                if (iodppn.MiscInfo.Length == iodppn.PhoneNumbers.Length)
                {
                    tempMiscInfo = iodppn.MiscInfo[i];
                }

                if (long.TryParse(Helpers.UtilityHelper.CleanPhone(iodppn.PhoneNumbers[i]), out tP))
                {
                    // Only add a number once per iteration.  This is purely a saftey precaution.
                    if (!ret.Contains(tP))
                    {
                        DataRow dr = dtPhoneNumbers.NewRow();
                        dr[0] = iodppn.OutboundDialPlanID;
                        dr[1] = tP;
                        dr[2] = Attempts;
                        dr[3] = iodppn.StartTime;
                        if (tempMiscInfo.Length > 0)
                            dr[4] = tempMiscInfo;
                        else
                            dr[4] = DBNull.Value;
                        ret.Add(tP);
                        dtPhoneNumbers.Rows.Add(dr);
                        iodppn.StartTime = iodppn.StartTime.AddMilliseconds(MillisecondsBetweenCalls);
                    }
                }
            }

            if (dtPhoneNumbers.Rows.Count > 0)
            {
                using (SqlConnection c = new SqlConnection(Configuration.GetConnectionString("PBXDbConnection")))
                {
                    c.Open();
                    using (SqlBulkCopy sbc = new SqlBulkCopy(c))
                    {
                        sbc.DestinationTableName = "[Dialer].[PhoneNumber]";
                        sbc.ColumnMappings.Add(0, 2);
                        sbc.ColumnMappings.Add(1, 3);
                        sbc.ColumnMappings.Add(2, 4);
                        sbc.ColumnMappings.Add(3, 5);
                        sbc.ColumnMappings.Add(4, 6);
                        sbc.WriteToServer(dtPhoneNumbers);
                        sbc.Close();
                    }

                    // Reactivates a dialplan since new numbers were inserted.
                    SqlCommand cmd = new SqlCommand("[Dialer].[sp_ReactivateOutboundDialplan]", c);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@OutboundDialPlanID", SqlDbType.Int).Value = iodppn.OutboundDialPlanID;
                    cmd.ExecuteNonQuery();
                }
            }

            return ret;
        }

        public async Task<Response> StartOutboundDialPlan(OutboundDialPlanInformation PlanInformation, IPAddress remoteip)
        {
            var ret = new Response<int>();
            // Pass to Database Table that PBX Servers can query
            Dictionary<string, string> dialPlanVariables = new Dictionary<string, string>();
            foreach (var item in PlanInformation.DialPlanVariables)
            {
                dialPlanVariables.Add(item.VariableName.Trim(), item.VariableValue.Trim());
            }

            int OutboundDialPlanID = await InsertOutboundDialPlan(PlanInformation.ClientKey, PlanInformation.DialPlanID, PlanInformation.Attempts, PlanInformation.CallerID, dialPlanVariables, PlanInformation.ReferenceID, remoteip, PlanInformation.NextAttemptInSeconds);
            
           
            switch (OutboundDialPlanID)
            {
                case -1:
                    ret.Error = "Bad Dialplan ID";
                    ret.Succeeded = false;
                    break;
                default:
                    break;
            }

            if (OutboundDialPlanID == 0)
            {
                ret.Error = "No valid Phone Numbers";
                ret.Succeeded = false;
            }
            else
            {
                ret.Error = "No valid Phone Numbers";
                ret.Succeeded = true;
                ret.Data = OutboundDialPlanID;
            }

            return ret;
        }

        private async Task<int> InsertOutboundDialPlan(Guid ClientKey, Guid DialPlanKey, int Attempts, string CallerID, Dictionary<string, string> dialPlanVariables, string ReferenceID, IPAddress EndpointAddress, int nextAttemptInSeconds)
        {
            int OutboundDialPlanID = 0;

            long lCallerID = 0;
            if (!long.TryParse(CallerID, out lCallerID))
            {
                lCallerID = 0;
            }

            if (Attempts <= 0)
            {
                Attempts = 1;
            }
            else if (Attempts > 5)
            {
                Attempts = 5;
            }

            if (Attempts > 1)
            {
                if (nextAttemptInSeconds < 1)
                {
                    nextAttemptInSeconds = 60;
                }
            }

            if (ReferenceID != null && ReferenceID.Length > 100)
            {
                ReferenceID = ReferenceID.Substring(0, 100);
            }
            var clientid = await _context.Clients.Where(x => x.LicenseKey == ClientKey).Select(x => x.ClientId).FirstOrDefaultAsync();
            if (clientid == default)
            {
                return -1; //bad clientid
            }

            var diaplanid = await _context.DialPlans.Where(x => x.DialPlanKey == DialPlanKey && x.ClientId == clientid).Select(x => x.DialPlanId).FirstOrDefaultAsync();
            if (diaplanid == default)
            {
                return -2; //bad
            }
            var outbounddialplan = new OutboundDialPlan
            {
                ClientId = clientid,
                RemoteIp = Helpers.UtilityHelper.IPtoInt(EndpointAddress),
                DialPlanId = diaplanid,
                CallerId = lCallerID,
                AttemptsPerNumber = (byte)Attempts,
                NextAttemptInSeconds = (short)nextAttemptInSeconds,
                ReferenceId = String.IsNullOrEmpty(ReferenceID) ? null : ReferenceID,
            };

            // insert into db
            _context.OutboundDialPlans.Add(outbounddialplan);
            await _context.SaveChangesAsync();

            if (outbounddialplan.OutboundDialPlanId > 0)
            {
                OutboundDialPlanID = outbounddialplan.OutboundDialPlanId;

                var dialplanvars = new List<OutboundDialPlanVariable>();
                foreach (var item in dialPlanVariables)
                {

                    var variable = new OutboundDialPlanVariable
                    {
                        OutboundDialPlanId = outbounddialplan.OutboundDialPlanId
                    };

                    if (item.Key.Length <= 50)
                    {
                        variable.Name = item.Key;

                    }
                    else
                    {
                        variable.Name = item.Key.Substring(0, 50);
                    }

                    if (item.Value.Length <= 4000)
                    {
                        variable.Value = item.Value;
                    }
                    else
                    {
                        variable.Value = item.Value.Substring(0, 4000);
                    }

                    dialplanvars.Add(variable);
                    variable = null;
                }
                await _context.OutboundDialPlanVariables.AddRangeAsync(dialplanvars);
            }

            return OutboundDialPlanID;
        }

        /// <summary>
        /// Starts a Dialplan on an already running channel.
        /// </summary>
        /// <param name="ChannelID"></param>
        /// <param name="DialPlanID"></param>
        /// <param name="SessionVariables"></param>
        /// <returns></returns>
        public async Task<bool> StartDialPlanOnChannel(Guid ChannelID, Guid DialPlanID, System.Collections.Generic.Dictionary<string, string> SessionVariables)
        {
            IPAddress pbxIP = await UtilityHelper.FindPBXByChannelKey(_context, ChannelID);
            if (pbxIP != IPAddress.None)
            {
                using (PBXControlWCFClient pc = new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                   new EndpointAddress(new Uri($"net.tcp://{pbxIP}:8523/PBXControl"))))
                {
                    return await pc.StartDialPlanOnChannelAsync(ChannelID, DialPlanID, SessionVariables);
                }
            }
            return false;
        }
    }
}

