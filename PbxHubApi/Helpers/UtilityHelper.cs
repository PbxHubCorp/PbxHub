using System;
using System.Net;
using System.Text;
using System.Collections.Generic;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.PbxModels;
using System.Threading.Tasks;
using PbxHubApi.Database.Contexts.SqlServer;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;

namespace PbxHubApi.Helpers
{
    static class UtilityHelper
    {
        public static Dictionary<string, string> ParseSpecialArgs(string Args)
        {
            Dictionary<string, string> SpecialArgs = new Dictionary<string, string>();

            if (Args == null)
            {
                return SpecialArgs;
            }

            Args = Args.Replace("\\r", "~cr~");
            Args = Args.Replace("\\n", "~lf~");
            Args = Args.Replace("\\;", "~!~");
            Args = Args.Replace("\\=", "~@~");
            Args = Args.Replace("\\\\", "~#~");
            foreach (var item in Args.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (item.Contains("="))
                {
                    string name = item.Substring(0, item.IndexOf("=")).Replace("~!~", ";").Replace("~@~", "=").Replace("~#~", "\\\\").ToLower().Trim();
                    string val = item.Substring(item.IndexOf("=") + 1).Replace("~!~", ";").Replace("~@~", "=").Replace("~#~", "\\\\").Replace("~cr~", "\r").Replace("~lf~", "\n");
                    if (!SpecialArgs.ContainsKey(name))
                        SpecialArgs.Add(name, val);
                }
            }
            return SpecialArgs;
        }

        public static (bool error, string specialargs) SpecialArgsBuilder(string destinationtype, object obj1, object obj2 = null, string ext = null)
        {
            string specialargs = "";
            var error = true;
            switch (destinationtype.ToLower())
            {
                case "unassigned":
                    specialargs = "voice=Amy;text=Invalid option, please try again";
                    error = false;
                    break;
                case "timecheck":
                    try
                    {
                        var sb = new StringBuilder($"extension={ext};");
                        var openhours = (OpenHours)obj1;
                        var pbxtimezone = (PbxTimeZone)obj2;
                        if (pbxtimezone != null)
                        {
                            sb.Append($"TimeZoneId={pbxtimezone.PbxTimeZoneId};");
                        }
                        sb.Append($"TimeToStart={openhours.StartTime.ToString("HH:mm")};");
                        sb.Append($"TimeToEnd={openhours.EndTime.ToString("HH:mm")};");
                        sb.Append($"WeekdayStart={openhours.StartDay};");
                        sb.Append($"WeekdayEnd={openhours.EndDay};");
                        specialargs = sb.ToString();
                        error = false;
                    }
                    catch (Exception e)
                    {
                        return (error, e.ToString());
                    }
                    break;
                case "sound_playtts":
                    try
                    {
                        var text = (string)obj1;
                        specialargs = $"voice=Amy;text={text}";
                        error = false;
                    }
                    catch (Exception e)
                    {
                        return (error, e.ToString());
                    }
                    break;
                case "sound_playsound":
                    try
                    {
                        var sound = (GreetingSound)obj1;
                        specialargs = $"soundid={sound.SoundId};soundfile={sound.SoundFile}";
                        error = false;
                    }
                    catch (Exception e)
                    {
                        return (error, e.ToString());
                    }
                    break;
                case "numberpool":
                    try
                    {
                        var sb = new StringBuilder();
                        var numberPool = (NumberPoolName)obj1;
                        sb.Append($"numberpoolnameid={numberPool.NumberPoolNameId};");
                        sb.Append("todial={todial}");
                        specialargs = sb.ToString();
                        error = false;
                    }
                    catch (Exception e)
                    {
                        return (error, e.ToString());
                    }
                    break;
                case "queue_queuewait":
                    try
                    {
                        var queue = (Pbxqueue)obj1;
                        specialargs = $"queueid={queue.QueueKey}";
                        error = false;
                    }
                    catch (Exception e)
                    {
                        return (error, e.ToString());
                    }

                    break;

                default:
                    break;
            }
            return (error, specialargs);
        }

        public static OpenHours ParseDateTimeArgs(string args)
        {
            var OpenHours = new OpenHours();
            var SpecialArgs = ParseSpecialArgs(args);
            if (SpecialArgs.Count > 0)
            {
                DateTime CompareDate;

                foreach (var item in SpecialArgs)
                {
                    switch (item.Key)
                    {
                        case "timetostart":
                            {
                                if (DateTime.TryParse(item.Value, out CompareDate))
                                {
                                    OpenHours.StartTime = CompareDate;
                                }
                            }
                            break;
                        case "timetoend":
                            {
                                if (DateTime.TryParse(item.Value, out CompareDate))
                                {
                                    OpenHours.EndTime = CompareDate;
                                }
                            }
                            break;
                        case "weekdaystart":
                            {
                                DayOfWeek dow = FindDOW(item.Value, DayOfWeek.Sunday);
                                OpenHours.StartDay = dow;
                            }
                            break;
                        case "weekdayfinish":
                        case "weekdayend":
                            {
                                // parse DOW
                                DayOfWeek dow = FindDOW(item.Value, DayOfWeek.Saturday);
                                OpenHours.EndDay = dow;
                            }
                            break;
                        case "monthdaystart":
                            {
                                int MonthDay;
                                if (int.TryParse(item.Value, out MonthDay))
                                {

                                }
                            }
                            break;
                        case "monthdayfinish":
                        case "monthdayend":
                            {
                                int MonthDay;
                                if (int.TryParse(item.Value, out MonthDay))
                                {


                                }
                            }
                            break;
                        case "monthstart":
                            {
                                int Month;
                                if (int.TryParse(item.Value, out Month))
                                {


                                }
                            }
                            break;
                        case "monthend":
                            {
                                int Month;
                                if (int.TryParse(item.Value, out Month))
                                {

                                }
                            }
                            break;
                        case "exactdate":
                            {
                                if (DateTime.TryParse(item.Value, out CompareDate))
                                {

                                }
                            }
                            break;

                        default:
                            break;
                    }
                }

            }
            return OpenHours;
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

        private static DayOfWeek FindDOW(string DayToFind, DayOfWeek dayOfWeek)
        {
            DayOfWeek dow = dayOfWeek;
            switch (DayToFind.Trim().Substring(0, 3).ToLower())
            {
                case "sun":
                    dow = DayOfWeek.Sunday;
                    break;
                case "mon":
                    dow = DayOfWeek.Monday;
                    break;
                case "tue":
                    dow = DayOfWeek.Tuesday;
                    break;
                case "wed":
                    dow = DayOfWeek.Wednesday;
                    break;
                case "thu":
                    dow = DayOfWeek.Thursday;
                    break;
                case "fri":
                    dow = DayOfWeek.Friday;
                    break;
                case "sat":
                    dow = DayOfWeek.Saturday;
                    break;
                default:
                    break;
            }
            return dow;
        }

        public static string CleanPhone(string phone)
        {
            string tempPhone = "";
            bool e194 = false;
            try
            {
                phone = phone.ToLower();

                //VHLLC check for and remove prefix
                //if (phone.Contains("*")) // this causes issues with sip packets like sip:*17577575744@blah.com
                //{
                //    var starindex = phone.ToLower().IndexOf("*") + 1;
                //    var startindex = phone.ToLower().IndexOf(":") + 1;
                //    phone = phone.Remove(startindex, starindex - startindex);
                //}

                string tempStr = string.Empty;
                bool FoundNumber = false;
                // clean all, but numbers and x for extension
                for (int i = 0; i < phone.Length; i++)
                {
                    tempStr = phone.Substring(i, 1);
                    if (FoundNumber == false && tempStr == "+")
                    {
                        e194 = true;
                    }
                    else if (IsNumeric(tempStr))
                    {
                        FoundNumber = true;
                        tempPhone += tempStr;
                    }
                    else if (tempStr == "@")
                        break;
                }

                if (e194)
                    return tempPhone;

                // U.S. / Canadian number
                if (tempPhone.Length > 1 && tempPhone[0] == '1')
                {
                    tempPhone = tempPhone.Substring(1);
                }

                if (tempPhone.Length > 4 && tempPhone.Substring(0, 3) == "011")
                {
                    // international
                    tempPhone = tempPhone.Substring(3);

                }
                else
                {
                    if (tempPhone.Length > 9)
                    {
                        tempPhone = tempPhone.Substring(0, 10);

                        tempPhone = "1" + tempPhone;
                    }
                    else
                        return "Unknown";
                }
            }
            catch
            {
                return "Unknown";
            }

            return tempPhone;
        }

        private static bool IsNumeric(string s)
        {
            int ret;
            if (int.TryParse(s, out ret))
                return true;
            else
                return false;
        }

        public static int IPtoInt(IPAddress IPAddr)
        {
            byte[] baIP = IPAddr.GetAddressBytes();
            byte tB = baIP[0];
            baIP[0] = baIP[3];
            baIP[3] = tB;
            tB = baIP[1];
            baIP[1] = baIP[2];
            baIP[2] = tB;
            return BitConverter.ToInt32(baIP, 0);
        }
        
        /// <summary>
        /// Converts Sound Data from short[] to byte[].  This one doesn't allocate with memory with Marshal, Buffer.BlockCopy 
        /// has better perfomance with smaller audio packets than Marshal.Copy
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static byte[] ConvertSoundData(short[] data)
        {
            var bytes = data.Length * 2;
            var output = new byte[bytes];
            Buffer.BlockCopy(data, 0, output, 0, bytes);
            return output;
        }

        public static short[] ConvertSoundData(byte[] data)
        {
            IntPtr heapSound = Marshal.AllocHGlobal(data.Length);
            short[] output = ConvertSoundData(data, heapSound);
            Marshal.FreeHGlobal(heapSound);
            return output;

        }

        public static short[] ConvertSoundData(byte[] data, IntPtr soundHeap)
        {
            int shorts = data.Length / 2;
            //Copy sound to unmanaged space
            Marshal.Copy(data, 0, soundHeap, data.Length);
            //Create byte array with enough space to hold data
            short[] output = new short[shorts];
            //Copy sound data from unmanaged space into byte array
            Marshal.Copy(soundHeap, output, 0, shorts);
            //Free the unmanaged space
            return output;
        }

        /// <summary>
        /// Mixes two PCM 16-bit streams together.  The length must be equal.  Suggested to be 160 bytes (20ms of 8k 16bit mono)
        /// </summary>
        /// <param name="Source1"></param>
        /// <param name="Source2"></param>
        public static short[] MixAudio(short[] Source1, short[] Source2)
        {
            return MixAudio(Source1, 0, Source2, 0, Source1.Length);
        }

        public static short[] MixAudio(short[] Source1, int Source1Index, short[] Source2, int Source2Index, int Length)
        {
            //System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            //sw.Start();
            short[] ret = new short[Length];

            for (int x = 0; x < Length; x++)
            {

                if (Source2[x + Source2Index] < -20 || Source2[x + Source2Index] > 20) // source 2 has some noise.  Let's mix it if source 1 is noisy too
                {
                    if (Source1[x + Source1Index] < -20 || Source1[x + Source1Index] > 20)
                    {
                        int a = Source2[x + Source2Index] + 32768;
                        int b = Source1[x + Source1Index] + 32768;

                        if (a < 32768 && b < 32768)
                        {
                            ret[x] = (short)(((a * b) / 32768) - 32768);
                        }
                        else
                        {
                            ret[x] = (short)((2 * (a + b) - (a * b) / 32768 - 65535) - 32768); // c1 contains mixed value now
                            //Source1[x] = (short)((a + b) / 2); // c1 contains mixed value now
                        }


                    }
                    else
                    {
                        ret[x] = Source2[x];
                    }
                }
                else
                {
                    ret[x] = Source1[x];
                }

            }
            //sw.Stop();
            //Console.WriteLine(sw.ElapsedTicks.ToString());

            return ret;
        }

        public static Int16[] UlawDecodeToInt16(byte[] arr)
        {
            Int16[] ret = new Int16[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                ret[i] = AudioCodecs.MuLawDecoder.MuLawDecompressTable[arr[i]];
            }
            return ret;
        }

        public static string DecryptData(string encryptedText, string encryptionKey)
        {
            var objrij = new RijndaelManaged();
            objrij.Mode = CipherMode.CBC;
            objrij.Padding = PaddingMode.PKCS7;

            objrij.KeySize = 0x80;
            objrij.BlockSize = 0x80;
            var encryptedTextByte = Convert.FromBase64String(encryptedText);
            var passBytes = Encoding.UTF8.GetBytes(encryptionKey);
            var encryptionKeyBytes = new byte[0x10]; 
            var len = passBytes.Length;
            if (len > encryptionKeyBytes.Length)
            {
                len = encryptionKeyBytes.Length;
            }
            Array.Copy(passBytes, encryptionKeyBytes, len);
            objrij.Key = encryptionKeyBytes;
            objrij.IV = encryptionKeyBytes;
            var textByte = objrij.CreateDecryptor().TransformFinalBlock(encryptedTextByte, 0, encryptedTextByte.Length);
            return Encoding.UTF8.GetString(textByte);  //it will return readable string  
        }

        /// <summary>
        /// Only works if the sample tate is 8000 with Sample Times block align 16000
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string GetTimeFromLength(int length)
        {
            var seconds = length / 16000;
            var time = TimeSpan.FromSeconds(seconds);
            return time.ToString(@"hh\:mm\:ss");
        }

        public static string EncryptData(string textData, string encryptionKey)
        {
            RijndaelManaged objrij = new RijndaelManaged();
            //set the mode for operation of the algorithm   
            objrij.Mode = CipherMode.CBC;
            //set the padding mode used in the algorithm.   
            objrij.Padding = PaddingMode.PKCS7;
            //set the size, in bits, for the secret key.   
            objrij.KeySize = 0x80;
            //set the block size in bits for the cryptographic operation.    
            objrij.BlockSize = 0x80;
            //set the symmetric key that is used for encryption & decryption.    
            var passBytes = Encoding.UTF8.GetBytes(encryptionKey);
            //set the initialization vector (IV) for the symmetric algorithm    
            var encryptionKeyBytes = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };

            var len = passBytes.Length;
            if (len > encryptionKeyBytes.Length)
            {
                len = encryptionKeyBytes.Length;
            }
            Array.Copy(passBytes, encryptionKeyBytes, len);

            objrij.Key = encryptionKeyBytes;
            objrij.IV = encryptionKeyBytes;

            //Creates a symmetric AES object with the current key and initialization vector IV.    
            var objTransform = objrij.CreateEncryptor();
            var textDataByte = Encoding.UTF8.GetBytes(textData);
            //Final transform the test string.  
            return Convert.ToBase64String(objTransform.TransformFinalBlock(textDataByte, 0, textDataByte.Length));
        }
    }
}
