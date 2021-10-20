using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.StaticPeerModels
{
    public class StaticPeerDto
    {
        public int StaticPeerId { get; set; }
        public Guid StaticPeerKey { get; set; }
        public string StaticPeerName { get; set; }
        public string Address { get; set; }
        public short Port { get; set; }
        public bool DefaultRoute { get; set; }
        public short MaxChannels { get; set; }
        public string BindServer { get; set; }
        public Guid DefaultDialPlan { get; set; }
        public byte RingTime { get; set; }
        public byte? RateDeckId { get; set; }
        public bool Enabled { get; set; }
        public string ProviderPrefix { get; set; }

        public static StaticPeerDto ToDto(PbxStaticPeer peer) =>
            new StaticPeerDto
            {
                StaticPeerId = peer.StaticPeerId,
                StaticPeerKey = peer.StaticPeerKey,
                StaticPeerName = peer.StaticPeerName,
                Address = peer.Address,
                Port = peer.Port,
                DefaultRoute = peer.DefaultRoute,
                MaxChannels = peer.MaxChannels,
                BindServer = peer.BindServer,
                DefaultDialPlan = peer.DefaultDialPlan,
                RingTime = peer.RingTime,
                RateDeckId = peer.RateDeckId,
                Enabled = peer.Enabled,
                ProviderPrefix = peer.Providerprefix
            };

        public static PbxStaticPeer FromDto(StaticPeerDto peer) =>
            new PbxStaticPeer
            {
                StaticPeerId = peer.StaticPeerId,
                StaticPeerKey = peer.StaticPeerKey,
                StaticPeerName = peer.StaticPeerName,
                Address = peer.Address,
                Port = peer.Port,
                DefaultRoute = peer.DefaultRoute,
                MaxChannels = peer.MaxChannels,
                BindServer = peer.BindServer,
                DefaultDialPlan = peer.DefaultDialPlan,
                RingTime = peer.RingTime,
                RateDeckId = peer.RateDeckId,
                Enabled = peer.Enabled,
                Providerprefix = peer.ProviderPrefix
            };

        public static void Merge(StaticPeerDto sp, ref PbxStaticPeer psp)
        {
            psp.StaticPeerId = sp.StaticPeerId;
            psp.StaticPeerKey = sp.StaticPeerKey;
            psp.StaticPeerName = sp.StaticPeerName;
            psp.Address = sp.Address;
            psp.Port = sp.Port;
            psp.DefaultRoute = sp.DefaultRoute;
            psp.MaxChannels = sp.MaxChannels;
            psp.BindServer = sp.BindServer;
            psp.DefaultDialPlan = sp.DefaultDialPlan;
            psp.RingTime = sp.RingTime;
            psp.RateDeckId = sp.RateDeckId;
            psp.Enabled = sp.Enabled;
            psp.Providerprefix = sp.ProviderPrefix;
        }
    }
}
