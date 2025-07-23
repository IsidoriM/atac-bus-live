using CallingClasses;
using DocumentFormat.OpenXml.EMMA;
using System;
using WriteLog.Core;
using WriteLog.Models;

namespace Landscape.Server
{
    //public static class Log
    //{
    //    public static void Init(string connectionString)
    //    {
    //        Logging.Init(connectionString);
    //    }

    //    public static void WriteError(String text, string Logger, string Thread, string Microservizio, Exception ex)
    //    {
    //        LogParCom logCom = new LogParCom()
    //        {
    //            User = "NoUser",
    //            IpAdress = "NoIpAdr",
    //            Thread = Thread,
    //            Microservizio = Microservizio
    //        };
    //        LogPar log = new LogPar()
    //        {
    //            Logger = Logger,
    //            Message = text
    //        };
    //        Logging.WriteLog(log, logCom, 2, ex);
    //    }

    //    public static void WriteInfo(String text, string Logger, string Thread, string Microservizio)
    //    {
    //        LogParCom logCom = new LogParCom()
    //        {
    //            User = "NoUser",
    //            IpAdress = "NoIpAdr",
    //            Thread = Thread,
    //            Microservizio = Microservizio
    //        };
    //        LogPar log = new LogPar()
    //        {
    //            Logger = Logger,
    //            Message = text
    //        };
    //        Logging.WriteLog(log, logCom, 4, null);
    //    }
    //}
}