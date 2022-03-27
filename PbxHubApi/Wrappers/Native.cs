using System.Runtime.InteropServices;
using System.Text;

namespace PbxHubApi.Wrappers
{
    public class Native
    {
        [DllImport("ConvertSound.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int ConvertSound(StringBuilder inputname, StringBuilder outputname);

        [DllImport("ConvertSound.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int ResampleWave(StringBuilder inputname, StringBuilder outputname);

        public static int ConvertSound(string inputname, string outputname)
        {
            StringBuilder inputBuf = new StringBuilder(inputname);
            StringBuilder outputBuf = new StringBuilder(outputname);

            int ret = ConvertSound(inputBuf, outputBuf);

            return ret;
        }

        public static int ResampeWave(string inputname, string outputname)
        {
            StringBuilder inputBuf = new StringBuilder(inputname);
            StringBuilder outputBuf = new StringBuilder(outputname);

            int ret = ResampleWave(inputBuf, outputBuf);

            return ret;
        }
    }
}
