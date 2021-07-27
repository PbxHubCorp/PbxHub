using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.Databases.Microsoft.Pbx;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.SharedModels;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Common.Services
{
    static class UtilityService
    {

        public static Dictionary<string, string> ParseSpecialArgs(string Args)
        {

            Dictionary<string, string> SpecialArgs = new Dictionary<string, string>();

            if (Args == null)
            {
                return SpecialArgs;
            }

            // we will need the \ escape char.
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

        public static async Task<(bool error, string specialargs)> SpecialArgsBuilder(string destinationtype, object obj1, object obj2 = null, string ext = null)
        {
            string specialargs = "";
            var error = true;
            switch (destinationtype.ToLower())
            {
                case "unnasigned":
                    specialargs = "voice=Amy;text=Invalid option, please try again";
                    error = false;
                    break;
                case "timecheck":
                    //extension=open;TimeZoneId=16;TimeToStart=8am;TimeToEnd=5pm;WeekdayStart=Monday;WeekdayEnd=Friday;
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
                    //voice=Amy;text=This attendant was created using the template. This is the Open Message. You Can choose from options Zero through Nine, additionally you can choose Star or Pound as well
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
                    
                    break;
                case "numberpool":
                    //numberpoolnameid=4;todial={todial}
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
                    //queueid=5FF540F3-7040-4BA4-9B79-6893270C15FC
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
                //int TimeZoneID = 16;

                //if (SpecialArgs.ContainsKey("timezoneid"))
                //{
                //    if (!int.TryParse(SpecialArgs["timezoneid"], out TimeZoneID))
                //        TimeZoneID = 16;
                //}

                // TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById(_context.PbxTimeZones.AsNoTracking().Where(x => x.PbxTimeZoneId == TimeZoneID).FirstOrDefault().ToString());

                // DateTime LocalDateTime = DateTime.UtcNow.Add(tzi.GetUtcOffset(DateTime.UtcNow));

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

        public static int IPtoInt(System.Net.IPAddress IPAddr)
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

        public static IPAddress InttoIP(int? IPint)
        {
            byte[] baIP = BitConverter.GetBytes((int)IPint);
            byte tB = baIP[0];
            baIP[0] = baIP[3];
            baIP[3] = tB;
            tB = baIP[1];
            baIP[1] = baIP[2];
            baIP[2] = tB;
            return new IPAddress(baIP);
        }

    }
}
