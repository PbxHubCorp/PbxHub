using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PbxHubApi.Database.CallRecordingModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using PbxHubApi.Database.Repos;
using PbxHubApi.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using Serilog;

namespace PbxHubApi.Services
{
    public interface ICallRecordingService
    {
        Task<Response<byte[]>> GetCallRecording(int cdrId, Guid channelId, string fileName);
    }

    public class CallRecordingService : ICallRecordingService
    {
        public IConfiguration Configuration { get; }
        private readonly SCdynePBXContext _pbxContext;
        private readonly ICallRecordingRepo _callRecRepo;
        private readonly ILogger _logger;

        public CallRecordingService(SCdynePBXContext pbxContext, ICallRecordingRepo crr, ILogger logger)
        {
            _pbxContext = pbxContext;
            _callRecRepo = crr;
            _logger = logger.ForContext<CallRecordingService>();
        }

        public async Task<Response<byte[]>> GetCallRecording(int cdrId, Guid channelId, string fileName)
        {
            try
            {
                var cdrInfo = await _pbxContext.CallRecords
                         .AsNoTracking()
                         .Where(x => x.CdrId == cdrId
                                     && x.ChannelId == channelId)
                         .FirstOrDefaultAsync();

                if (cdrInfo == default)
                {
                    return Response<byte[]>.Failed(Array.Empty<byte>(), "CdrId or Channel Id Not Found");
                }


                var li = await _pbxContext.MonitorStorageLocations
                       .AsNoTracking()
                       .Where(x => x.MonitorStorageLocationId == cdrInfo.MonitorStorageLocationId
                                   || x.Parent == cdrInfo.MonitorStorageLocationId)
                       .ToListAsync();

                if (li == null || li.Count == 0)
                {
                    return Response<byte[]>.Failed(Array.Empty<byte>(), "Call Recording Storage Location Not Found");
                }

                var location = new MonitorStorageLocation();
                if (li.Count > 0)
                {
                    foreach (var item in li)
                    {
                        if (item.LocationId == cdrInfo.MonitorStorageLocationId)
                        {
                            location = item;
                            break;
                        }

                        if (item.Available)
                        {
                            location = item;
                        }
                    }
                }

                var ip = UtilityHelper.IntToIPString(location.MonitorServerIp);

                var queue = _callRecRepo.GetCallRecording(
                    new MonitorInfo(location.Unclocation,
                        cdrInfo.CallStart,
                        UtilityHelper.IntToIPString(location.MonitorServerIp),
                        location.Available,
                        cdrInfo.ClientId,
                        channelId,
                        cdrId));

                if (queue.IsEmpty)
                {
                    return Response<byte[]>.Failed(Array.Empty<byte>(), "Could Not Get Sound Data");
                }

                var inSa = new Dictionary<uint, short[]>();
                var outSa = new Dictionary<uint, short[]>();
                uint timeStampStart = 0;
                uint timeStampEnd = 0;

                while (queue.TryDequeue(out var sa))
                {
                    if (sa.Outgoing)
                    {
                        outSa[(uint)sa.TimeStamp] = UtilityHelper.UlawDecodeToInt16(sa.SoundArray);
                    }
                    else
                    {
                        inSa[(uint)sa.TimeStamp] = UtilityHelper.UlawDecodeToInt16(sa.SoundArray);
                    }

                    if (outSa.Count == 0 && inSa.Count == 0)
                    {
                        return Response<byte[]>.Failed(Array.Empty<byte>(), "Could Not Get Sound Data");
                    }

                    timeStampStart = outSa.Count > 0 ? outSa.Keys.Min() : inSa.Keys.Min();

                    if (inSa.Count > 0 && inSa.Keys.Min() < timeStampStart)
                    {
                        timeStampStart = inSa.Keys.Min();
                    }

                    if (outSa.Count > 0)
                    {
                        timeStampEnd = outSa.Keys.Max();
                        timeStampEnd += (uint)outSa[outSa.Keys.Max()].Length;
                    }

                    if (inSa.Count > 0 && inSa.Keys.Max() > timeStampEnd)
                    {
                        timeStampEnd = inSa.Keys.Max();
                        timeStampEnd += (uint)inSa[inSa.Keys.Max()].Length;
                    }
                }

                // Let's process
                if (outSa.Count <= 0 && inSa.Count <= 0)
                {
                    return Response<byte[]>.Failed(Array.Empty<byte>(), "No Sound Data");
                }

                long length = timeStampEnd - timeStampStart + 320;
                var saInTotal = new short[length];
                var saOutTotal = new short[length];

                foreach (var sA in outSa)
                {
                    try
                    {
                        if (sA.Key != 0)
                        {
                            System.Buffer.BlockCopy(sA.Value, 0, saOutTotal, (int)(sA.Key - timeStampStart) * 2,
                                sA.Value.Length * 2);
                        }

                    }
                    catch (Exception e)
                    {
                        const string error = "OutSa Block Copy Error!";
                        _logger.Error(e, error);
                    }
                }

                GC.Collect();

                foreach (var sA in inSa)
                {
                    try
                    {
                        if (sA.Key != 0)
                        {
                            System.Buffer.BlockCopy(sA.Value, 0, saInTotal, (int)(sA.Key - timeStampStart) * 2,
                                sA.Value.Length * 2);
                        }

                    }
                    catch (Exception e)
                    {
                        const string error = "InSa Block Copy Error!";
                        _logger.Error(e, error);
                    }
                }

                GC.Collect();

                var mixedShorts = UtilityHelper.MixAudio(saInTotal, saOutTotal);

                GC.Collect();

                var soundBinary = UtilityHelper.ConvertSoundData(mixedShorts);

                if (soundBinary == null) return Response<byte[]>.Failed(Array.Empty<byte>(), "Could Not Convert Sound Data");

                if (soundBinary.Length <= 100) return Response<byte[]>.Failed(Array.Empty<byte>(), "Sound Data is not Long Enough");

                var ms = new MemoryStream();
                var writer = new BinaryWriter(ms, Encoding.ASCII);
                writer.Write(ASCIIEncoding.ASCII.GetBytes("RIFF"));
                writer.Write(soundBinary.Length + 36);
                writer.Write(ASCIIEncoding.ASCII.GetBytes("WAVE"));
                writer.Write(ASCIIEncoding.ASCII.GetBytes("fmt "));
                writer.Write(16); // subchunk size: 16 for pcm
                writer.Write((short)1); // pcm
                writer.Write((short)1); // mono
                writer.Write(8000); // 8000 hz
                writer.Write(16000); // sample times BlockAlign
                writer.Write((short)2); // (short)(channels * (bits / 8));
                writer.Write((short)16);
                writer.Write(ASCIIEncoding.ASCII.GetBytes("data"));
                writer.Write(soundBinary.Length);
                writer.Write(soundBinary);
                writer.Flush();
                ms.Position = 0;
                var data = ms.ToArray();

                ms.DisposeAsync();
                writer.DisposeAsync();

                return Response<byte[]>.Success(data, "Call Recording Found");
            }
            catch (Exception e)
            {
                const string error = "Failed To Get Call Recording!";
                _logger.Error(e, error);
                return Response<byte[]>.Failed(Array.Empty<byte>(), error);
            }
        }
    }
}
