using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Routes
{
    #region RootPhoneNumber
    public static class RootPhoneNumbersEndpoints
    {
        private const string ApiUrlBase = @"/api/RootPhoneNumbers";

        public static string GetList(ListParameters param) =>
            $"{ApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string Create() =>
            $"{ApiUrlBase}";

        public static string Update() =>
            $"{ApiUrlBase}";

        public static string Delete(int rootPhoneNumberId) =>
            $"{ApiUrlBase}/{rootPhoneNumberId}";
    }
    #endregion

    #region PbxServer

    public static class PbxServersEndpoints
    {
        private const string ApiUrlBase = @"/api/PbxServers";

        public static string GetList(ListParameters param) =>
            $"{ApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string Create() =>
            $"{ApiUrlBase}";

        public static string Get(string machineName) =>
            $"{ApiUrlBase}/{machineName}";

        public static string Update(string machineName) =>
            $"{ApiUrlBase}/{machineName}";

        public static string Delete(string machineName) =>
            $"{ApiUrlBase}/{machineName}";
    }

    #endregion

    #region StaticPeer

    public static class StaticPeersEndpoints
    {
        private const string ApiUrlBase = @"/api/StaticPeers";

        public static string GetList(ListParameters param) =>
            $"{ApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string Create() =>
            $"{ApiUrlBase}";

        public static string Get(int staticPeerId) =>
            $"{ApiUrlBase}/{staticPeerId}";

        public static string Update(int staticPeerId) =>
            $"{ApiUrlBase}/{staticPeerId}";

        public static string Delete(int staticPeerId) =>
            $"{ApiUrlBase}/{staticPeerId}";
    }

    #endregion

    #region MonitorStorageLocation

    public static class MonitorsEndPoints
    {
        private const string ApiUrlBase = @"/api/MonitorStorageLocaions";

        public static string GetList(ListParameters param) =>
            $"{ApiUrlBase}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string Create() =>
            $"{ApiUrlBase}";

        public static string Get(int monitorId) =>
            $"{ApiUrlBase}/{monitorId}";

        public static string Update(int monitorId) =>
            $"{ApiUrlBase}/{monitorId}";

        public static string Delete(int monitorId) =>
            $"{ApiUrlBase}/{monitorId}";
    }

    #endregion
}
