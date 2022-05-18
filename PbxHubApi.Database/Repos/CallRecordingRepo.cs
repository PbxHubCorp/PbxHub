using Npgsql;
using System.Collections.Concurrent;
using System.Data;
using Microsoft.Extensions.Options;
using PbxHubApi.Database.CallRecordingModels;
using NpgsqlTypes;
using PbxHubApi.Database.Settings;

namespace PbxHubApi.Database.Repos
{
    public interface ICallRecordingRepo
    {
        ConcurrentQueue<ChannelSoundArray> GetCallRecording(MonitorInfo monitorInfo);
    }

    public class CallRecordingRepo : ICallRecordingRepo
    {
        private CprServerSettings _cprDb;
        public CallRecordingRepo(IOptionsMonitor<CprServerSettings> settings)
        {
            _cprDb = settings.CurrentValue;
            settings.OnChange(updatedSettings => _cprDb = updatedSettings);
        }

        public ConcurrentQueue<ChannelSoundArray> GetCallRecording(MonitorInfo monitorInfo)
        {
            var ret = new ConcurrentQueue<ChannelSoundArray>();
            var schemaExists = false;
            var year = monitorInfo.CallStart.ToString("yyyy");
            
            var connectionString = new NpgsqlConnectionStringBuilder
            {
                Database = _cprDb.DataBaseNameBase + year,
                Password = _cprDb.Password,
                ApplicationName = _cprDb.ApplicationName,
                Username = _cprDb.Username,
                Host = monitorInfo.IPAddress
            }.ToString();
            
            using (var pc = new NpgsqlConnection(connectionString))
            {
                pc.Open();
                using (var cmd = new NpgsqlCommand("public.schemaexists", pc))
                {
                    cmd.Parameters.Add("_clientid", NpgsqlDbType.Integer).Value = monitorInfo.ClientId;
                    cmd.CommandType = CommandType.StoredProcedure;
                    var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        schemaExists = dr.GetBoolean(0);
                    }
                }
                pc.Close();
            }

            if (!schemaExists)
            {
                return ret;
            }
            
            using (var pc = new NpgsqlConnection(connectionString))
            {
                pc.Open();
                using (var cmd = new NpgsqlCommand("public.getcallrecording", pc))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("_cdrid", NpgsqlDbType.Integer).Value = monitorInfo.CdrId;
                    cmd.Parameters.Add("_clientid", NpgsqlDbType.Integer).Value = monitorInfo.ClientId;
                    var dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        var toAdd = new ChannelSoundArray
                        {
                            TimeStamp = (int)dr[0],
                            Outgoing = (bool)dr[1],
                            SoundArray = (byte[])dr[2]
                        };
                        ret.Enqueue(toAdd);
                        toAdd = null;
                    }
                    pc.Close();
                }
            }
            return ret;
        }
    }
}
