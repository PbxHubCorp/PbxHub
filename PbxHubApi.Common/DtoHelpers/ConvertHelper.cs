using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHubApi.Common.ReportingModels;

namespace PbxHubApi.Common.DtoHelpers
{
    static class ConvertHelper
    {
        public static List<int> ConvertStringToIntList(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return null;
            }

            var ret = new List<int>();
            var values = str.Split(',');

            for (int i = 0; i < values.Length; i++)
            {
                ret.Add(Int32.Parse(values[i]));
            }

            return ret;
        }

        public static string ConvertIntListToString(List<int> values)
        {
            if (values == null)
            {
                return string.Empty;
            }

            string str = string.Empty;

            foreach (var v in values)
            {
                str += v.ToString() + ",";
            }

            return str.Remove(str.Length - 1, 1);
        }

        public static List<FieldType> ConvertStringToFieldList(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return null;
            }

            var ret = new List<FieldType>();
            var values = str.Split(',');

            for (int i = 0; i < values.Length; i++)
            {
                FieldType fieldType = (FieldType)Enum.ToObject(typeof(FieldType), Int32.Parse(values[i]));
                ret.Add(fieldType);
            }

            return ret;
        }

        public static string ConvertFieldListToString(List<FieldType> fields)
        {
            if (fields == null)
            {
                return string.Empty;
            }

            string str = string.Empty;

            foreach (var f in fields)
            {
                
                str += ((int)f).ToString() + ",";
            }

            return str.Remove(str.Length - 1, 1);
        }

        public static List<SegmentFieldType> ConvertStringToSegmentFieldList(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return null;
            }

            var ret = new List<SegmentFieldType>();
            var values = str.Split(',');

            for (int i = 0; i < values.Length; i++)
            {
                SegmentFieldType segType = (SegmentFieldType)Enum.ToObject(typeof(SegmentFieldType), Int32.Parse(values[i]));
                ret.Add(segType);
            }

            return ret;
        }

        public static string ConvertSegmentFieldListToString(List<SegmentFieldType> fields)
        {
            if (fields == null)
            {
                return string.Empty;
            }

            string str = string.Empty;

            foreach (var f in fields)
            {
                str += ((int)f).ToString() + ",";
            }

            return str.Remove(str.Length - 1, 1);
        }

        public static FilterMode ConvertStringToFilterMode(string str)
        {
            var bitArray = new BitArray(str.Select(s => s == '1').ToArray());

            var filterMode = new FilterMode();

            if (bitArray.Length == 2)
            {
                filterMode.UserSelect = bitArray[0];
                filterMode.QueueSelect = bitArray[1];
            }

            return filterMode;
        }

        public static string ConvertFilterModeToString(FilterMode filterMode)
        {
            if (filterMode == null)
            {
                return "00";
            }

            var userSelect = filterMode.UserSelect == true ? "1" : "0";
            var queueSelect = filterMode.QueueSelect == true ? "1" : "0";

            return $"{userSelect}{queueSelect}";
        }

        public static StateFilter ConvertStringToStateFilter(string str)
        {
            var bitArray = new BitArray(str.Select(s => s == '1').ToArray());

            var stateFilter = new StateFilter();

            if (bitArray.Length == 4)
            {
                stateFilter.DNDTime = bitArray[0];
                stateFilter.TalkTime = bitArray[1];
                stateFilter.IdleTime = bitArray[2];
                stateFilter.WrapTime = bitArray[3];
            }

            return stateFilter;
        }

        public static string ConvertStateFilterToString(StateFilter stateFilter)
        {
            if (stateFilter == null)
            {
                return "0000";
            }

            var dndTime = stateFilter.DNDTime == true ? "1" : "0";
            var talkTime = stateFilter.TalkTime == true ? "1" : "0";
            var idleTime = stateFilter.IdleTime == true ? "1" : "0";
            var wrapTime = stateFilter.WrapTime == true ? "1" : "0";

            return $"{dndTime}{talkTime}{idleTime}{wrapTime}";
        }

        public static CallCountFilter ConvertStringToCallCountFilter(string str)
        {
            var bitArray = new BitArray(str.Select(s => s == '1').ToArray());

            var callCountFilter = new CallCountFilter();

            if (bitArray.Length == 3)
            {
                callCountFilter.Missed = bitArray[0];
                callCountFilter.Answered = bitArray[1];
                callCountFilter.Dialed = bitArray[2];
            }

            return callCountFilter;
        }

        public static string ConvertCallCountFilterToString(CallCountFilter callCountFilter)
        {
            if (callCountFilter == null)
            {
                return "000";
            }

            var missed = callCountFilter.Missed == true ? "1" : "0";
            var answered = callCountFilter.Answered == true ? "1" : "0";
            var dialed = callCountFilter.Dialed == true ? "1" : "0";

            return $"{missed}{answered}{dialed}";
        }

        public static CallCountState ConvertStringToCallCountState(string str)
        {
            var bitArray = new BitArray(str.Select(s => s == '1').ToArray());

            var callCountState = new CallCountState();

            if (bitArray.Length == 6)
            {
                callCountState.Queue = bitArray[0];
                callCountState.Direct = bitArray[1];
                callCountState.InternalState = bitArray[2];
                callCountState.Dialer = bitArray[3];
                callCountState.OverallTotal = bitArray[4];
                callCountState.IncludedTotal = bitArray[5];
            }

            return callCountState;
        }

        public static string ConvertCallCountStateToString(CallCountState callCountState)
        {
            if (callCountState == null)
            {
                return "000000";
            }

            var queue = callCountState.Queue == true ? "1" : "0";
            var direct = callCountState.Direct == true ? "1" : "0";
            var internalStr = callCountState.InternalState == true ? "1" : "0";
            var dialer = callCountState.Dialer == true ? "1" : "0";
            var overallTotal = callCountState.OverallTotal == true ? "1" : "0";
            var includedTotal = callCountState.IncludedTotal == true ? "1" : "0";

            return $"{queue}{direct}{internalStr}{dialer}{overallTotal}{includedTotal}";
        }
    }
}
