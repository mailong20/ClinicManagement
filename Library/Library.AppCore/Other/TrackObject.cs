using System;
using System.Collections.Generic;
using System.Text;

namespace Library.AppCore.Other
{
    public class TrackObject
    {
        public static void SaveLog(ref DateTime dtmCurrent, string strMessage)
        {
            TimeSpan tspTime = DateTime.Now - dtmCurrent;
            FileLogger.LogAction("TrackLog.txt", strMessage + ": " + tspTime.TotalMilliseconds);
            dtmCurrent = DateTime.Now;
        }
    }
}
