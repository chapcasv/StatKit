using System;
using MCP.DataModel.Utils;
using MCP.DataModels.Attributes;

namespace MCP.DataModels.BaseModels
{
    [System.Serializable]
    public class Shop : BaseItem
    {
        public int[] boxIds = new int[0];
        public bool haveTime = false;
        public int dayStart = 0;
        public int dayEnd = 0;
        public GameEventTime[] gameEventTimes = new GameEventTime[0];
    }

    [Serializable]
    public class GameEventTime : BaseModel
    {
        public int dayOfWeek = -1;
        public string timeStart = "";
        public string timeEnd = "";
        public string StringTimeStart(DateTime now)
        {
            var utc = now.ToUniversalTime();
            return utc.ToString("yyyy-MM-dd") + "T" + timeStart;
        }

        public DateTime DateTimeStart(DateTime now)
        {
            var d = DataUtils.StringToTime(StringTimeStart(now));
            return d;
        }

        public string StringTimeEnd(DateTime now)
        {
            var utc = now.ToUniversalTime();
            return utc.ToString("yyyy-MM-dd") + "T" + timeEnd;
        }

        public DateTime DateTimeEnd(DateTime now)
        {
            var d = DataUtils.StringToTime(StringTimeEnd(now));
            return d;
        }
    }
}




