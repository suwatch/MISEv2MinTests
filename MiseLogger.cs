//------------------------------------------------------------------------------
// <copyright file="MiseLogger.cs" company="Microsoft">
//     Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

using Microsoft.Identity.ServiceEssentials;
using Microsoft.IdentityModel.Abstractions;

namespace MISEv2MinTests
{
    public class MiseLogger : IMiseLogger
    {
        public static readonly MiseLogger Instance = new MiseLogger();

        public bool IsEnabled(LogSeverityLevel logSeverityLevel) => true;

        public void Log(string message, LogSeverityLevel logSeverityLevel)
        {
            Console.WriteLine($"[{logSeverityLevel}] {message}");
        }

        //public bool IsEnabled(EventLogLevel eventLogLevel) => true;
        ////{
        ////    var enabledLevel = Enum.TryParse<EventLogLevel>(MiseUtilities.GetHostingConfiguration(Constants.AADMiseLogLevel, string.Empty), out var value)
        ////        ? value : EventLogLevel.Critical;
        ////    return eventLogLevel <= enabledLevel;
        ////}

        //public void Log(LogEntry entry)
        //{
        //    if (entry is null)
        //    {
        //        return;
        //    }

        //    if (_logger is not null)
        //    {
        //        _logger($"[{entry.EventLogLevel}] {DateTime.UtcNow:s}Z {entry.Message}");
        //        return;
        //    }

        //    Console.WriteLine($"[{entry.EventLogLevel}] {entry.Message}");
        //}
    }
}