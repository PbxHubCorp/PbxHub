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
using Serilog;

namespace PbxHubApi.Services
{
    public interface IPbxControlService
    {
        Task<IPAddress> GetPbxIpByChannelKey(Guid channelKey);
        Task<IPAddress> GetPbxIpByUserKey(Guid userKey);
        Task<Response<List<string>>> GetPeers(string machineName);
        Task<List<long>> InsertOutboundDialPlanPhoneNumbers(InsertOutboundDialPlanPhoneNumbers iodppn);
        Task<Response> StartOutboundDialPlan(OutboundDialPlanInformation planInformation, IPAddress remoteIp);
        Task<Response<bool>> StartDialPlanOnChannel(Guid channelKey, Guid DialPlanID, Dictionary<string, string> sessionVariables);
    }

    public class PbxControlService : IPbxControlService
    {
        private readonly SCdynePBXContext _context;
        public IConfiguration Configuration { get; }
        private readonly ILogger _logger;

        public PbxControlService(SCdynePBXContext context, ILogger logger)
        {
            _context = context;
            _logger = logger.ForContext<PbxControlService>();
        }
     
        public async Task<Response<List<string>>> GetPeers(string machineName)
        {
            try
            {
                var response = await new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                       new EndpointAddress(new Uri($"net.tcp://{machineName}:8523/PBXControl"), new DnsEndpointIdentity("localhost")))
                    .GetPeersAsync();
                var peers = response.ToList();
                return peers.Count > 0 ? Response<List<string>>.Success(peers, "Peers Returned Successfully") : Response<List<string>>.Failed("No Peers Returned");
            }
            catch (Exception e)
            {
                const string error = "Failed to get Peers!";
                _logger.Error(e, error);
                return Response<List<string>>.Failed(error);
            }
        }

        public async Task<List<long>> InsertOutboundDialPlanPhoneNumbers(InsertOutboundDialPlanPhoneNumbers iodppn)
        {
            var ret = new List<long>();
            var serverTime = _context.SqlTimes.FromSqlRaw("SELECT GETUTCDATE() as ServerTime").First();
            var sqlTime = serverTime.ServerTime;

            if (iodppn.StartTime < sqlTime)
            {
                iodppn.StartTime = (DateTime)sqlTime;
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

            byte attempts = 1;
            var millisecondsBetweenCalls = 60000 / iodppn.CallsPerMinute;

            var client = await _context.Clients
                .AsNoTracking()
                .Where(x => x.LicenseKey == iodppn.ClientID)
                .FirstOrDefaultAsync();

            if (client == null)
            {
                return ret;
            }

            var outboundDialPlan = await _context.OutboundDialPlans
                .AsNoTracking().
                Where(x => x.OutboundDialPlanId == iodppn.OutboundDialPlanID && x.ClientId == client.ClientId)
                .FirstOrDefaultAsync();

            if (outboundDialPlan == null)
            {
                return ret;
            }

            var dtPhoneNumbers = new DataTable();
            dtPhoneNumbers.Columns.Add(new DataColumn("OutboundDialPlanID", typeof(int)));
            dtPhoneNumbers.Columns.Add(new DataColumn("PhoneNumber", typeof(long)));
            dtPhoneNumbers.Columns.Add(new DataColumn("AttemptsRemaining", typeof(byte)));
            dtPhoneNumbers.Columns.Add(new DataColumn("NextDialAttempt", typeof(DateTime)));
            dtPhoneNumbers.Columns.Add(new DataColumn("MiscInfo", typeof(string)));

            var tempMiscInfo = "";
            for (var i = 0; i < iodppn.PhoneNumbers.Length; i++)
            {

                if (iodppn.MiscInfo.Length == iodppn.PhoneNumbers.Length)
                {
                    tempMiscInfo = iodppn.MiscInfo[i];
                }

                if (!long.TryParse(Helpers.UtilityHelper.CleanPhone(iodppn.PhoneNumbers[i]), out var tP)) continue;
                // Only add a number once per iteration.  This is purely a safety precaution.
                if (ret.Contains(tP)) continue;

                var dr = dtPhoneNumbers.NewRow();
                dr[0] = iodppn.OutboundDialPlanID;
                dr[1] = tP;
                dr[2] = attempts;
                dr[3] = iodppn.StartTime;
                if (tempMiscInfo.Length > 0)
                {
                    dr[4] = tempMiscInfo;
                }
                else
                {
                    dr[4] = DBNull.Value;
                }
                ret.Add(tP);
                dtPhoneNumbers.Rows.Add(dr);
                iodppn.StartTime = iodppn.StartTime.AddMilliseconds(millisecondsBetweenCalls);
            }

            if (dtPhoneNumbers.Rows.Count <= 0) return ret;

            await using var c = new SqlConnection(Configuration.GetConnectionString("PBXDbConnection"));
            c.Open();
            using (var sbc = new SqlBulkCopy(c))
            {
                sbc.DestinationTableName = "[Dialer].[PhoneNumber]";
                sbc.ColumnMappings.Add(0, 2);
                sbc.ColumnMappings.Add(1, 3);
                sbc.ColumnMappings.Add(2, 4);
                sbc.ColumnMappings.Add(3, 5);
                sbc.ColumnMappings.Add(4, 6);
                await sbc.WriteToServerAsync(dtPhoneNumbers);
                sbc.Close();
            }

            // Reactivates a dial plan since new numbers were inserted.
            var cmd = new SqlCommand("[Dialer].[sp_ReactivateOutboundDialPlan]", c);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@OutboundDialPlanID", SqlDbType.Int).Value = iodppn.OutboundDialPlanID;
            cmd.ExecuteNonQuery();

            return ret;
        }

        public async Task<Response> StartOutboundDialPlan(OutboundDialPlanInformation PlanInformation, IPAddress remoteip)
        {
            var ret = new Response<int>();
            // Pass to Database Table that PBX Servers can query
            var dialPlanVariables = new Dictionary<string, string>();
            foreach (var item in PlanInformation.DialPlanVariables)
            {
                dialPlanVariables.Add(item.VariableName.Trim(), item.VariableValue.Trim());
            }

            var outboundDialPlanId = await InsertOutboundDialPlan(PlanInformation.ClientKey, PlanInformation.DialPlanID, PlanInformation.Attempts, PlanInformation.CallerID, dialPlanVariables, PlanInformation.ReferenceID, remoteip, PlanInformation.NextAttemptInSeconds);


            switch (outboundDialPlanId)
            {
                case -1:
                    ret.Error = "Bad Dialplan ID";
                    ret.Succeeded = false;
                    break;
                default:
                    break;
            }

            if (outboundDialPlanId == 0)
            {
                ret.Error = "No valid Phone Numbers";
                ret.Succeeded = false;
            }
            else
            {
                ret.Error = "No valid Phone Numbers";
                ret.Succeeded = true;
                ret.Data = outboundDialPlanId;
            }

            return ret;
        }

        private async Task<int> InsertOutboundDialPlan(Guid ClientKey, Guid DialPlanKey, int Attempts, string CallerID, Dictionary<string, string> dialPlanVariables, string ReferenceID, IPAddress EndpointAddress, int nextAttemptInSeconds)
        {
            var outboundDialPlanId = 0;

            if (!long.TryParse(CallerID, out var lCallerID))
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

            if (ReferenceID?.Length > 100)
            {
                ReferenceID = ReferenceID.Substring(0, 100);
            }

            var clientId = await _context.Clients.Where(x => x.LicenseKey == ClientKey).Select(x => x.ClientId).FirstOrDefaultAsync();
            if (clientId == default)
            {
                return -1; //bad clientId
            }

            var diaPlanId = await _context.DialPlans.Where(x => x.DialPlanKey == DialPlanKey && x.ClientId == clientId).Select(x => x.DialPlanId).FirstOrDefaultAsync();
            if (diaPlanId == default)
            {
                return -2; //bad
            }

            var outboundDialPlan = new OutboundDialPlan
            {
                ClientId = clientId,
                RemoteIp = Helpers.UtilityHelper.IPtoInt(EndpointAddress),
                DialPlanId = diaPlanId,
                CallerId = lCallerID,
                AttemptsPerNumber = (byte)Attempts,
                NextAttemptInSeconds = (short)nextAttemptInSeconds,
                ReferenceId = String.IsNullOrEmpty(ReferenceID) ? null : ReferenceID,
            };

            // insert into db
            _context.OutboundDialPlans.Add(outboundDialPlan);
            await _context.SaveChangesAsync();

            if (outboundDialPlan.OutboundDialPlanId > 0)
            {
                outboundDialPlanId = outboundDialPlan.OutboundDialPlanId;

                var dialPlanVars = new List<OutboundDialPlanVariable>();
                foreach (var item in dialPlanVariables)
                {
                    var variable = new OutboundDialPlanVariable
                    {
                        OutboundDialPlanId = outboundDialPlan.OutboundDialPlanId,
                        Name = item.Key.Length <= 50 ? item.Key : item.Key.Substring(0, 50),
                        Value = item.Value.Length <= 4000 ? item.Value : item.Value.Substring(0, 4000)
                    };

                    dialPlanVars.Add(variable);
                }
                await _context.OutboundDialPlanVariables.AddRangeAsync(dialPlanVars);
            }

            return outboundDialPlanId;
        }

        /// <summary>
        /// Starts a DialPlan on an already running channel.
        /// </summary>
        /// <param name="ChannelID"></param>
        /// <param name="DialPlanID"></param>
        /// <param name="SessionVariables"></param>
        /// <returns></returns>
        public async Task<Response<bool>> StartDialPlanOnChannel(Guid ChannelID, Guid DialPlanID, System.Collections.Generic.Dictionary<string, string> SessionVariables)
        {
            try
            {
                var pbxIp = await GetPbxIpByChannelKey(ChannelID);
                if (Equals(pbxIp, IPAddress.None))
                {
                    return Response<bool>.Failed("Channel Not Found");
                }

                return await new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                   new EndpointAddress(new Uri($"net.tcp://{pbxIp}:8523/PBXControl")))
                    .StartDialPlanOnChannelAsync(ChannelID, DialPlanID, SessionVariables)
                    ? Response<bool>.Success(true, "Dial Plan Started") : Response<bool>.Failed("Dial Plan Not Started");
            }
            catch (Exception e)
            {
                const string error = "Failed To Start Dial Plan on Channel!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task<IPAddress> GetPbxIpByUserKey(Guid UserKey)
        {
            var pbxIptInt = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.UserKey == UserKey)
                .Select(x => x.PbxIp)
                .FirstOrDefaultAsync();

            if (IPAddress.TryParse(Helpers.UtilityHelper.IntToIPString(pbxIptInt), out IPAddress pbxIP))
            {
                return pbxIP;
            }
            else
            {
                return IPAddress.None;
            }
        }

        public async Task<IPAddress> GetPbxIpByChannelKey(Guid channelKey)
        {
            var pbxIptInt = await _context.CurrentChannels
                .AsNoTracking()
                .Where(x => x.ChannelId == channelKey)
                .Select(x => x.PbxIp)
                .FirstOrDefaultAsync();

            if (IPAddress.TryParse(Helpers.UtilityHelper.IntToIPString(pbxIptInt), out IPAddress pbxIP))
            {
                return pbxIP;
            }
            else
            {
                return IPAddress.None;
            }
        }
    }
}

