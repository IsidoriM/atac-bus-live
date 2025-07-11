using CallingClasses;
using log4net.Util;
using System;
using System.Collections.Generic;
using WriteLog.Models;

namespace WriteLog.Core
{
    public class Logging
    {
        public static void Init(string connectionString)
        {
            //WriteLog4Db.Init(connectionString);
        }

        public static void Insert(LogDati _request)
        {
            WriteLog(_request.App, _request.logCom, _request.Tipo, _request.Err);
        }

        public static void WriteLog(LogPar App, LogParCom logCom, int Tipo, Exception Err)
        {
            WriteLog4Files.Write(App, logCom, Tipo, Err);
            //WriteLog4Db.Write(App, logCom, Tipo, Err);
        }

        public static LogLandscape GetSingle(long id)
        {
            return WriteLog4Db.ReadByID(id);
        }

        public static List<LogLandscape> GetAll()
        {
            return WriteLog4Db.GetAll();
        }

    }
}
