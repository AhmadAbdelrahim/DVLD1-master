using System;
using System.Diagnostics;

namespace DVLD11_PresentationLayer.Global_Classes
{
    internal static class clsEventLog
    {
        public static void AppEventLog(string message, EventLogEntryType type)
        {
            string sourceAppName = "DVLD1";

            if (!EventLog.SourceExists(sourceAppName))
            {
                EventLog.CreateEventSource(sourceAppName, "Application");
            }

            EventLog.WriteEntry(sourceAppName, message, type);
        }
    }
}