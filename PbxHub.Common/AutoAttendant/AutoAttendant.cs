using System;
using System.Collections.Generic;
using PbxHub.Common.Sounds;
using PbxHub.Common.Shared;

namespace PbxHub.Common.AutoAttendant
{
    public class AutoAttendant
    {
        public int id { get; set; }
        public string planName { get; set; }
        public Nullable<int> clientId { get; set; }
        public Nullable<int> type { get; set; }
        public List<Did> didList { get; set; }
        public OpenHours openHours1 { get; set; }
        public OpenHours openHours2 { get; set; }
        public OpenHours openHours3 { get; set; }
        public List<DigitRoute> routing { get; set; }
        public bool ttsForOpenGreeting { get; set; }
        public bool ttsForClosedGreeting { get; set; }
        public string openGreetingText { get; set; }
        public string closedGreetingText { get; set; }
        public GreetingSound openGreetingSoundFile { get; set; }
        public GreetingSound closedGreetingSoundFile { get; set; }
        public PbxTimeZone timeZone { get; set; }

        public string ttsOpenGreetingType => ttsForOpenGreeting ? "Text" : "Sound";
        public string ttsClosedGreetingType => ttsForClosedGreeting ? "Text" : "Sound";
        public bool timeBased => (openHours1 != null || openHours2 != null || openHours3 != null) ? true : false;
        public string openGreetingSoundFileName => openGreetingSoundFile != null ? openGreetingSoundFile.soundFile : null;
        public string closedGreetingSoundFileName => closedGreetingSoundFile != null ? closedGreetingSoundFile.soundFile : null;

        public string timeZoneName
        {
            get
            {
                if (timeZone != null)
                {
                    return timeZone.standardName;
                }
                return "";
            }
            set
            {
                if (timeZone == null)
                {
                    timeZone = new PbxTimeZone();
                }
                timeZone.standardName = value;
            }
        }

        public string DidListStr
        {
            get
            {
                if (didList == null || didList.Count == 0)
                {
                    return "N/A";
                }
                else
                {
                    string firstNumber = didList[0].phoneNumber.ToString();
                    return firstNumber + " (" + didList.Count.ToString() + ")";
                }
            }
        }

        public bool ttsForGreeting
        {
            get
            {
                if (ttsForOpenGreeting == true && ttsForClosedGreeting == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            set
            {
                ttsForOpenGreeting = value;
                ttsForClosedGreeting = value;
            }
        }
    }
}