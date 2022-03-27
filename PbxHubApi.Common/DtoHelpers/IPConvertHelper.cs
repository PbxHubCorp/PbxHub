using System;
using System.Net;

namespace PbxHubApi.Common.DtoHelpers
{
    static class IPConvertHelper
    {
        public static int IPStringToInt(string IPAddrStr)
        {
            if (IPAddrStr == null)
            {
                return 0;
            }

            IPAddress IPAddr = IPAddress.Parse(IPAddrStr);
            byte[] baIP = IPAddr.GetAddressBytes();
            byte tB = baIP[0];
            baIP[0] = baIP[3];
            baIP[3] = tB;
            tB = baIP[1];
            baIP[1] = baIP[2];
            baIP[2] = tB;
            return BitConverter.ToInt32(baIP, 0);
        }

        public static string IntToIPString(int? IPint)
        {
            if (IPint == null)
            {
                return "0.0.0.0";
            }

            byte[] baIP = BitConverter.GetBytes(IPint.Value);
            byte tB = baIP[0];
            baIP[0] = baIP[3];
            baIP[3] = tB;
            tB = baIP[1];
            baIP[1] = baIP[2];
            baIP[2] = tB;
            IPAddress ip = new IPAddress(baIP);
            return ip.ToString();
        }
    }
}
